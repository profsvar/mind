using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.TcpModbus;

public class Server : IDisposable
{
	public const int DefaultPort = 503;

	public const int DefaultConnectionLimit = 1000;

	public const int DefaultTransactionLimit = 16;

	public const int DefaultSendBufferLimit = 65536;

	public static IEndianConverter EndianConverter = Prizma.Base.EndianConverter.BigEndianConverter;

	private readonly TcpListeningSocket _tcpListeningSocket;

	private readonly TransactionProcessor _transactionProcessor;

	private readonly int _connectionLimit;

	private readonly string _traceIdentity;

	private readonly object _locker = new object();

	private readonly LinkedList<TcpConnectingSocket> _useTracker;

	private readonly Dictionary<TcpConnectingSocket, LinkedListNode<TcpConnectingSocket>> _linkedListNodes;

	private readonly Dictionary<TcpConnectingSocket, byte[]> _buffers;

	private bool _isClosed;

	private int _started;

	public bool IsStarted
	{
		get
		{
			return Interlocked.CompareExchange(ref _started, 1, 1) == 1;
		}
		private set
		{
			if (value)
			{
				Interlocked.CompareExchange(ref _started, 1, 0);
			}
			else
			{
				Interlocked.CompareExchange(ref _started, 0, 1);
			}
		}
	}

	public Server(ServerBackend backend, int port = 503, int connectionLimit = 1000, int transactionLimit = 16, int sendBufferLimit = 65536)
	{
		if (backend == null)
		{
			throw new ArgumentNullException();
		}
		if (!NetHelper.IPPortValid(port) || connectionLimit <= 0 || transactionLimit <= 0 || sendBufferLimit <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_tcpListeningSocket = new TcpListeningSocket(port);
		_tcpListeningSocket.Accepted += tcpListeningSocket_Accepted;
		_traceIdentity = $"({port.ToString()})";
		_transactionProcessor = new TransactionProcessor(backend, transactionLimit, sendBufferLimit, _traceIdentity);
		_connectionLimit = connectionLimit;
		_useTracker = new LinkedList<TcpConnectingSocket>();
		_linkedListNodes = new Dictionary<TcpConnectingSocket, LinkedListNode<TcpConnectingSocket>>();
		_buffers = new Dictionary<TcpConnectingSocket, byte[]>();
		MessagesLS.Msg.TraceInformation(4201, _traceIdentity);
	}

	public void Start()
	{
		_tcpListeningSocket.StartListening();
		IsStarted = true;
		MessagesLS.Msg.TraceInformation(4202, _traceIdentity);
	}

	private void tcpListeningSocket_Accepted(object sender, TcpListeningSocketAcceptedEventArgs e)
	{
		TcpConnectingSocket clientSocket = e.ClientSocket;
		TcpConnectingSocket tcpConnectingSocket = null;
		clientSocket.Received += tcpConnectingSocket_Received;
		clientSocket.Closed += tcpConnectingSocket_Closed;
		try
		{
			clientSocket.NoDelay = true;
		}
		catch (TcpSocketException)
		{
			MessagesLS.Msg.TraceInformation(4204, _traceIdentity, clientSocket.RemoteEndPoint);
			return;
		}
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			LinkedListNode<TcpConnectingSocket> linkedListNode = new LinkedListNode<TcpConnectingSocket>(clientSocket);
			_linkedListNodes.Add(clientSocket, linkedListNode);
			_useTracker.AddFirst(linkedListNode);
			if (_linkedListNodes.Count > _connectionLimit)
			{
				tcpConnectingSocket = _useTracker.Last.Value;
			}
		}
		if (tcpConnectingSocket != null)
		{
			MessagesLS.Msg.TraceInformation(4205, _traceIdentity, tcpConnectingSocket.RemoteEndPoint);
			tcpConnectingSocket.Close();
		}
		e.ControlTaken = true;
		MessagesLS.Msg.TraceInformation(4203, _traceIdentity, clientSocket.RemoteEndPoint);
		clientSocket.ReceiveAsync().ContinueWith(delegate(Task t, object o)
		{
			if (t.Status == TaskStatus.Faulted)
			{
				TcpConnectingSocket tcpConnectingSocket2 = (TcpConnectingSocket)o;
				MessagesLS.Msg.TraceInformation(4204, _traceIdentity, tcpConnectingSocket2.RemoteEndPoint);
				tcpConnectingSocket2.Close();
			}
		}, clientSocket, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void tcpConnectingSocket_Closed(object sender, EventArgs e)
	{
		if (!(sender is TcpConnectingSocket tcpConnectingSocket))
		{
			return;
		}
		tcpConnectingSocket.Received -= tcpConnectingSocket_Received;
		tcpConnectingSocket.Closed -= tcpConnectingSocket_Closed;
		lock (_locker)
		{
			if (_linkedListNodes.TryGetValue(tcpConnectingSocket, out var value))
			{
				_useTracker.Remove(value);
				_linkedListNodes.Remove(tcpConnectingSocket);
				_buffers.Remove(tcpConnectingSocket);
				MessagesLS.Msg.TraceInformation(4207, _traceIdentity, tcpConnectingSocket.RemoteEndPoint);
			}
		}
		_transactionProcessor.ClientClosedNotification(tcpConnectingSocket);
	}

	private void tcpConnectingSocket_Received(object sender, TcpConnectingSocketReceivedEventArgs e)
	{
		if (!(sender is TcpConnectingSocket tcpConnectingSocket))
		{
			return;
		}
		bool flag = false;
		byte[] value2;
		lock (_locker)
		{
			if (!_linkedListNodes.TryGetValue(tcpConnectingSocket, out var value))
			{
				return;
			}
			if (value.Previous != null)
			{
				_useTracker.Remove(value);
				_useTracker.AddFirst(value);
			}
			if (_buffers.TryGetValue(tcpConnectingSocket, out value2))
			{
				value2 = ArrayHelper.ArrayCombine(value2, e.ReceivedData);
				flag = true;
			}
			else
			{
				value2 = e.ReceivedData;
			}
		}
		int num = value2.Length;
		bool flag2 = false;
		checked
		{
			while (num >= 6)
			{
				int num2 = 6 + EndianConverter.GetUShort(value2, 4);
				if (num2 < 8 || num2 > 260 || value2[2] != 0 || value2[3] != 0)
				{
					flag2 = true;
					break;
				}
				if (num < num2)
				{
					break;
				}
				byte[] indication;
				if (num == num2)
				{
					indication = value2;
					value2 = null;
					num = 0;
				}
				else
				{
					indication = ArrayHelper.ArrayCopy(value2, 0, num2);
					value2 = ArrayHelper.ArrayCopy(value2, num2, num - num2);
					num = value2.Length;
				}
				_transactionProcessor.ProcessIndication(tcpConnectingSocket, indication);
			}
		}
		if (value2 != null || flag)
		{
			lock (_locker)
			{
				if (value2 == null)
				{
					_buffers.Remove(tcpConnectingSocket);
				}
				else if (_linkedListNodes.ContainsKey(tcpConnectingSocket))
				{
					_buffers[tcpConnectingSocket] = value2;
				}
			}
		}
		if (flag2)
		{
			MessagesLS.Msg.TraceInformation(4206, _traceIdentity, tcpConnectingSocket.RemoteEndPoint);
			tcpConnectingSocket.Close(reset: true);
		}
	}

	public void Close()
	{
		TcpConnectingSocket[] array;
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			_isClosed = true;
			_tcpListeningSocket.Accepted -= tcpListeningSocket_Accepted;
			array = new TcpConnectingSocket[_useTracker.Count];
			_useTracker.CopyTo(array, 0);
		}
		_tcpListeningSocket.Close();
		TcpConnectingSocket[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Close();
		}
		MessagesLS.Msg.TraceInformation(4208, _traceIdentity);
	}

	public void Dispose()
	{
		Close();
	}
}
