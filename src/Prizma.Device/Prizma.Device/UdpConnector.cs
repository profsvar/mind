using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Prizma.Base;

namespace Prizma.Device;

public sealed class UdpConnector : IDisposable
{
	private static readonly int _maxQueueSize = 4096;

	private static readonly int _initialQueueSize = 128;

	private readonly AsyncCallback _asyncCallback;

	private readonly UdpClient _udpClient;

	private readonly IPEndPoint _remoteIPEndPoint;

	private readonly IPEndPoint _remoteIPEndPointForUdpClient;

	private readonly bool _broadcast;

	private readonly string _traceIdentity;

	private readonly Queue<UdpConnectorReceivedEventArgs> _receiveQueue = new Queue<UdpConnectorReceivedEventArgs>(_initialQueueSize);

	private readonly object _locker = new object();

	private int _receiveAsyncEnabled;

	private bool _inQueueProcessing;

	private int _closed;

	public bool ReceivedSubscribed => this.Received != null;

	public IPEndPoint RemoteIPEndPoint
	{
		get
		{
			if (_remoteIPEndPoint == null || _remoteIPEndPoint.Address == null)
			{
				return null;
			}
			return NetHelper.IPEndPointCopy(_remoteIPEndPoint);
		}
	}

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

	public int BytesAvailable
	{
		get
		{
			try
			{
				return _udpClient.Available;
			}
			catch (ObjectDisposedException inner)
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
			}
			catch (SocketException ex)
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
			}
		}
	}

	public event EventHandler<UdpConnectorReceivedEventArgs> Received;

	public UdpConnector(int localPort)
		: this(localPort, null, 0, broadcast: true, checkLocal: true, checkRemote: false)
	{
	}

	public UdpConnector(string remoteAddress, int remotePort)
		: this(0, remoteAddress, remotePort, broadcast: false, checkLocal: false, checkRemote: true)
	{
	}

	public UdpConnector(string remoteAddress, int remotePort, bool broadcast)
		: this(0, remoteAddress, remotePort, broadcast, checkLocal: false, checkRemote: true)
	{
	}

	public UdpConnector(byte[] remoteAddress, int remotePort)
		: this(0, ipAddressByte2String(remoteAddress), remotePort, broadcast: false, checkLocal: false, checkRemote: true)
	{
	}

	public UdpConnector(byte[] remoteAddress, int remotePort, bool broadcast)
		: this(0, ipAddressByte2String(remoteAddress), remotePort, broadcast, checkLocal: false, checkRemote: true)
	{
	}

	public UdpConnector(IPEndPoint remoteIpEndPoint)
		: this(0, remoteIpEndPoint.Address.ToString(), remoteIpEndPoint.Port, broadcast: false, checkLocal: false, checkRemote: true)
	{
	}

	public UdpConnector(IPEndPoint remoteIpEndPoint, bool broadcast)
		: this(0, remoteIpEndPoint.Address.ToString(), remoteIpEndPoint.Port, broadcast, checkLocal: false, checkRemote: true)
	{
	}

	public UdpConnector(int localPort, string remoteAddress, int remotePort)
		: this(localPort, remoteAddress, remotePort, broadcast: false, checkLocal: true, checkRemote: true)
	{
	}

	public UdpConnector(int localPort, string remoteAddress, int remotePort, bool broadcast)
		: this(localPort, remoteAddress, remotePort, broadcast, checkLocal: true, checkRemote: true)
	{
	}

	public UdpConnector(int localPort, byte[] remoteAddress, int remotePort)
		: this(localPort, ipAddressByte2String(remoteAddress), remotePort, broadcast: false, checkLocal: true, checkRemote: true)
	{
	}

	public UdpConnector(int localPort, byte[] remoteAddress, int remotePort, bool broadcast)
		: this(localPort, ipAddressByte2String(remoteAddress), remotePort, broadcast, checkLocal: true, checkRemote: true)
	{
	}

	public UdpConnector(int localPort, IPEndPoint remoteIpEndPoint)
		: this(localPort, remoteIpEndPoint.Address.ToString(), remoteIpEndPoint.Port, broadcast: false, checkLocal: true, checkRemote: true)
	{
	}

	public UdpConnector(int localPort, IPEndPoint remoteIpEndPoint, bool broadcast)
		: this(localPort, remoteIpEndPoint.Address.ToString(), remoteIpEndPoint.Port, broadcast, checkLocal: true, checkRemote: true)
	{
	}

	private UdpConnector(int localPort, string remoteAddress, int remotePort, bool broadcast, bool checkLocal, bool checkRemote)
	{
		_asyncCallback = receiveCallback;
		if (checkLocal && !NetHelper.IPPortValid(localPort))
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(101, localPort));
		}
		if (checkRemote)
		{
			if (remoteAddress == null)
			{
				remoteAddress = string.Empty;
			}
			IPAddress ipAddress;
			try
			{
				if (!NetHelper.TryParseIPv4Address(remoteAddress, out ipAddress))
				{
					throw new UdpConnectorException(MessagesLS.Msg.TraceError(100, remoteAddress));
				}
			}
			catch (ArgumentException inner)
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(100, remoteAddress), inner);
			}
			if (!NetHelper.IPPortValid(remotePort))
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(101, remotePort));
			}
			try
			{
				_remoteIPEndPoint = new IPEndPoint(ipAddress, remotePort);
			}
			catch (ArgumentOutOfRangeException inner2)
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(101, remotePort), inner2);
			}
		}
		else
		{
			_remoteIPEndPoint = null;
		}
		_traceIdentity = (checkLocal ? getTraceIdentity(localPort, _remoteIPEndPoint) : getTraceIdentity(_remoteIPEndPoint));
		_remoteIPEndPointForUdpClient = RemoteIPEndPoint;
		string text = (checkLocal ? localPort.ToString() : string.Empty);
		try
		{
			if (checkLocal)
			{
				_udpClient = new UdpClient(localPort, AddressFamily.InterNetwork);
			}
			else
			{
				_udpClient = new UdpClient(AddressFamily.InterNetwork);
			}
			if (_remoteIPEndPointForUdpClient != null && !broadcast)
			{
				_udpClient.Connect(_remoteIPEndPointForUdpClient);
				_broadcast = false;
			}
			else
			{
				_broadcast = true;
				if (!checkLocal)
				{
					_udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, 0));
				}
			}
			IPEndPoint iPEndPoint = (IPEndPoint)_udpClient.Client.LocalEndPoint;
			if (iPEndPoint != null)
			{
				_traceIdentity = getTraceIdentity(iPEndPoint.Port, _remoteIPEndPoint);
			}
		}
		catch (ArgumentOutOfRangeException inner3)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(101, text), inner3);
		}
		catch (ObjectDisposedException inner4)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner4);
		}
		catch (NullReferenceException inner5)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner5);
		}
		catch (SocketException ex2)
		{
			if (_udpClient != null)
			{
				try
				{
					_udpClient.Close();
				}
				catch (SocketException)
				{
				}
			}
			if (ex2.ErrorCode == 10048)
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(105, _traceIdentity, text), ex2);
			}
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex2.ErrorCode, ex2.Message), ex2);
		}
		MessagesLS.Msg.TraceVerbose(1000, _traceIdentity);
	}

	private static string ipAddressByte2String(byte[] input)
	{
		if (input == null || input.Length != 4)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			for (int i = 0; i < input.Length; i++)
			{
				stringBuilder.Append(input[i]);
				if (i != input.Length - 1)
				{
					stringBuilder.Append('.');
				}
			}
			return stringBuilder.ToString();
		}
	}

	private static string getTraceIdentity(int localPort, IPEndPoint remoteIPEndPoint)
	{
		if (remoteIPEndPoint != null)
		{
			return $"({localPort})@{remoteIPEndPoint.ToString()}";
		}
		return $"({localPort})";
	}

	private static string getTraceIdentity(IPEndPoint remoteIPEndPoint)
	{
		if (remoteIPEndPoint != null)
		{
			return remoteIPEndPoint.ToString();
		}
		return string.Empty;
	}

	public int Send(byte[] dgram)
	{
		return Send(dgram, (dgram == null) ? (-1) : dgram.Length);
	}

	public int Send(byte[] dgram, int bytes)
	{
		if (bytes < 0 || dgram == null)
		{
			return 0;
		}
		if (_remoteIPEndPoint == null)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(103, _traceIdentity));
		}
		int num = 0;
		int bytes2 = ((dgram.Length < bytes) ? dgram.Length : bytes);
		try
		{
			num = ((!_broadcast) ? _udpClient.Send(dgram, bytes2) : _udpClient.Send(dgram, bytes2, _remoteIPEndPointForUdpClient));
		}
		catch (ObjectDisposedException inner)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
		}
		catch (InvalidOperationException inner2)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(107, _traceIdentity), inner2);
		}
		catch (SocketException ex)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		if (Tracer.TraceHighFreq)
		{
			MessagesLS.Msg.TraceVerbose(1002, _traceIdentity, num);
		}
		if (bytes != num)
		{
			MessagesLS.Msg.TraceWarning(104, _traceIdentity, bytes, num);
		}
		return num;
	}

	public byte[] Receive(ref IPEndPoint ipEndPoint)
	{
		byte[] array;
		try
		{
			array = _udpClient.Receive(ref ipEndPoint);
		}
		catch (ObjectDisposedException inner)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		if (Tracer.TraceHighFreq)
		{
			int num = array.Length;
			if (_remoteIPEndPoint == null || !_remoteIPEndPoint.Address.Equals(ipEndPoint.Address))
			{
				MessagesLS.Msg.TraceVerbose(1006, _traceIdentity, num, ipEndPoint.ToString());
			}
			else
			{
				MessagesLS.Msg.TraceVerbose(1004, _traceIdentity, num);
			}
		}
		return array;
	}

	public bool ReceiveAsync()
	{
		if (Interlocked.CompareExchange(ref _receiveAsyncEnabled, 1, 0) != 0)
		{
			return false;
		}
		try
		{
			_udpClient.BeginReceive(_asyncCallback, null);
		}
		catch (ObjectDisposedException inner)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
		}
		catch (SocketException ex)
		{
			Interlocked.CompareExchange(ref _receiveAsyncEnabled, 0, 1);
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		MessagesLS.Msg.TraceVerbose(1003, _traceIdentity);
		return true;
	}

	private void receiveCallback(IAsyncResult ar)
	{
		IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
		byte[] array = null;
		if (IsClosed)
		{
			return;
		}
		bool flag = false;
		try
		{
			array = _udpClient.EndReceive(ar, ref remoteEP);
			if (Tracer.TraceHighFreq)
			{
				if (_remoteIPEndPoint == null || !_remoteIPEndPoint.Address.Equals(remoteEP.Address))
				{
					MessagesLS.Msg.TraceVerbose(1006, _traceIdentity, array.Length, remoteEP.ToString());
				}
				else
				{
					MessagesLS.Msg.TraceVerbose(1004, _traceIdentity, array.Length);
				}
			}
			if (array != null && array.Length != 0)
			{
				lock (_locker)
				{
					if (_receiveQueue.Count >= _maxQueueSize)
					{
						_receiveQueue.Dequeue();
					}
					_receiveQueue.Enqueue(new UdpConnectorReceivedEventArgs(array, remoteEP));
					if (!_inQueueProcessing)
					{
						flag = true;
						_inQueueProcessing = true;
					}
				}
			}
			_udpClient.BeginReceive(_asyncCallback, null);
		}
		catch (ObjectDisposedException)
		{
			return;
		}
		catch (NullReferenceException)
		{
			return;
		}
		catch (SocketException ex3)
		{
			MessagesLS.Msg.TraceError(199, _traceIdentity, ex3.ErrorCode, ex3.Message);
			return;
		}
		if (!flag)
		{
			return;
		}
		while (!IsClosed)
		{
			UdpConnectorReceivedEventArgs e;
			lock (_locker)
			{
				if (_receiveQueue.Count == 0)
				{
					_inQueueProcessing = false;
					break;
				}
				e = _receiveQueue.Dequeue();
			}
			OnRaiseReceivedEvent(e);
		}
	}

	public void SetReceiveBufferSize(int size)
	{
		if (size < 0)
		{
			return;
		}
		try
		{
			Socket client = _udpClient.Client;
			if (client == null)
			{
				throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity));
			}
			client.ReceiveBufferSize = size;
		}
		catch (ObjectDisposedException inner)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		MessagesLS.Msg.TraceVerbose(1007, _traceIdentity, size);
	}

	public void ClearReceiveBuffer()
	{
		IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
		int num = 0;
		try
		{
			while (_udpClient.Available > 0)
			{
				_udpClient.Receive(ref remoteEP);
				num++;
			}
			if (num > 0)
			{
				MessagesLS.Msg.TraceVerbose(1008, _traceIdentity, num);
			}
		}
		catch (ObjectDisposedException inner)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(106, _traceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
	}

	public void Close()
	{
		IsClosed = true;
		try
		{
			_udpClient.Close();
		}
		catch (SocketException ex)
		{
			throw new UdpConnectorException(MessagesLS.Msg.TraceError(199, _traceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		MessagesLS.Msg.TraceVerbose(1005, _traceIdentity);
	}

	public void Dispose()
	{
		try
		{
			Close();
		}
		catch (UdpConnectorException)
		{
		}
	}

	private void OnRaiseReceivedEvent(UdpConnectorReceivedEventArgs e)
	{
		this.Received?.Invoke(this, e);
	}
}
