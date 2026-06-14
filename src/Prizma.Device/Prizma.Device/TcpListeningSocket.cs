using System;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Threading;
using Prizma.Base;

namespace Prizma.Device;

public class TcpListeningSocket : IDisposable
{
	public const int DefaultBacklog = 10;

	private const string UnknownEndPoint = "?";

	private readonly Socket _socket;

	private readonly IPEndPoint _localEndPoint;

	private readonly int _backlog;

	private readonly AsyncCallback _acceptCallback;

	private readonly string _traceIdentity;

	private int _closed;

	private int _bound;

	private int _started;

	public bool AcceptedSubscribed => this.Accepted != null;

	public bool IsClosed
	{
		get
		{
			return Interlocked.CompareExchange(ref _closed, 1, 1) == 1;
		}
		private set
		{
			if (value)
			{
				Interlocked.CompareExchange(ref _closed, 1, 0);
			}
			else
			{
				Interlocked.CompareExchange(ref _closed, 0, 1);
			}
		}
	}

	public bool IsBound
	{
		get
		{
			return Interlocked.CompareExchange(ref _bound, 1, 1) == 1;
		}
		private set
		{
			if (value)
			{
				Interlocked.CompareExchange(ref _bound, 1, 0);
			}
			else
			{
				Interlocked.CompareExchange(ref _bound, 0, 1);
			}
		}
	}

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

	public event EventHandler<TcpListeningSocketAcceptedEventArgs> Accepted;

	public TcpListeningSocket(int port, int backlog = 10)
		: this(new IPEndPoint(IPAddress.Any, port), backlog)
	{
	}

	public TcpListeningSocket(IPEndPoint localEndPoint, int backlog = 10)
	{
		if (localEndPoint == null)
		{
			throw new ArgumentNullException();
		}
		if (localEndPoint.AddressFamily != AddressFamily.InterNetwork)
		{
			throw new ArgumentException();
		}
		_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		_acceptCallback = acceptCallback;
		_localEndPoint = NetHelper.IPEndPointCopy(localEndPoint);
		_traceIdentity = $"({(_localEndPoint.Address.Equals(IPAddress.Any) ? _localEndPoint.Port.ToString() : _localEndPoint.ToString())})";
		_backlog = backlog;
		MessagesLS.Msg.TraceVerbose(1000, _traceIdentity);
	}

	public void StartListening(bool exclusiveAddressUse = false)
	{
		if (Interlocked.CompareExchange(ref _started, 1, 0) == 1)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(120, _traceIdentity));
		}
		bool flag = false;
		try
		{
			if (!IsBound)
			{
				if (exclusiveAddressUse)
				{
					_socket.ExclusiveAddressUse = true;
				}
				_socket.Bind(_localEndPoint);
				MessagesLS.Msg.TraceVerbose(1050, _traceIdentity);
				IsBound = true;
			}
			_socket.Listen(_backlog);
			MessagesLS.Msg.TraceVerbose(1051, _traceIdentity);
			_socket.BeginAccept(_acceptCallback, null);
			flag = true;
		}
		catch (SocketException ex)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		catch (ObjectDisposedException inner)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
		}
		catch (SecurityException inner2)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(121, _traceIdentity), inner2);
		}
		catch (NotSupportedException inner3)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(122, _traceIdentity), inner3);
		}
		finally
		{
			if (!flag)
			{
				IsStarted = false;
			}
		}
	}

	private void acceptCallback(IAsyncResult ar)
	{
		Socket socket = null;
		string arg;
		try
		{
			socket = _socket.EndAccept(ar);
			arg = ((socket.RemoteEndPoint is IPEndPoint iPEndPoint) ? iPEndPoint.ToString() : "?");
		}
		catch (ObjectDisposedException)
		{
			return;
		}
		catch (SocketException ex2)
		{
			MessagesLS.Msg.TraceError(199, _traceIdentity, ex2.ErrorCode, ex2.Message);
			arg = "?";
		}
		try
		{
			if (socket != null)
			{
				MessagesLS.Msg.TraceVerbose(1052, _traceIdentity, arg);
				TcpConnectingSocket tcpConnectingSocket = new TcpConnectingSocket(socket);
				TcpListeningSocketAcceptedEventArgs tcpListeningSocketAcceptedEventArgs = new TcpListeningSocketAcceptedEventArgs(tcpConnectingSocket);
				OnRaiseAcceptedEvent(tcpListeningSocketAcceptedEventArgs);
				if (!tcpListeningSocketAcceptedEventArgs.ControlTaken)
				{
					tcpConnectingSocket.Close();
				}
			}
		}
		finally
		{
			try
			{
				if (!IsClosed)
				{
					_socket.BeginAccept(_acceptCallback, null);
				}
			}
			catch (ObjectDisposedException)
			{
			}
			catch (SocketException ex4)
			{
				MessagesLS.Msg.TraceError(199, _traceIdentity, ex4.ErrorCode, ex4.Message);
			}
		}
	}

	public void Close()
	{
		if (Interlocked.CompareExchange(ref _closed, 1, 0) != 1)
		{
			_socket.Close();
			MessagesLS.Msg.TraceVerbose(1005, _traceIdentity);
		}
	}

	public void Dispose()
	{
		Close();
	}

	private void OnRaiseAcceptedEvent(TcpListeningSocketAcceptedEventArgs e)
	{
		this.Accepted?.Invoke(this, e);
	}
}
