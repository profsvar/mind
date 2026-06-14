using System;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device;

public class TcpConnectingSocket : IDisposable
{
	private class SendState
	{
		public readonly TaskCompletionSource<bool> Tcs;

		public readonly byte[] Buffer;

		public readonly int Offset;

		public readonly int Size;

		public readonly SocketFlags Flags;

		public SendState(TaskCompletionSource<bool> tcs, byte[] buffer, int offset, int size, SocketFlags flags)
		{
			Tcs = tcs;
			Buffer = buffer;
			Offset = offset;
			Size = size;
			Flags = flags;
		}
	}

	public const int DefaultReceiveSize = 1024;

	private const string UnknownEndPointOrPort = "?";

	private readonly Socket _socket;

	private readonly AsyncCallback _receiveCallback;

	private readonly AsyncCallback _sendCallback;

	private readonly IPEndPoint _remoteEndPoint;

	private readonly bool _initiallyConnected;

	private string _traceIdentity = string.Empty;

	private int _receiveAsyncEnabled;

	private int _closed;

	public IPEndPoint RemoteEndPoint => NetHelper.IPEndPointCopy(_remoteEndPoint);

	public bool IsClosed => Interlocked.CompareExchange(ref _closed, 1, 1) == 1;

	public bool NoDelay
	{
		get
		{
			return (int)getSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug) != 0;
		}
		set
		{
			setSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, value ? 1 : 0);
		}
	}

	private string TraceIdentity => Interlocked.CompareExchange(ref _traceIdentity, null, null);

	public event EventHandler<TcpConnectingSocketReceivedEventArgs> Received;

	public event EventHandler<EventArgs> Closed;

	public TcpConnectingSocket(IPEndPoint remoteEndPoint)
	{
		if (remoteEndPoint == null)
		{
			throw new ArgumentNullException();
		}
		if (remoteEndPoint.AddressFamily != AddressFamily.InterNetwork)
		{
			throw new ArgumentException();
		}
		_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		_initiallyConnected = false;
		_remoteEndPoint = NetHelper.IPEndPointCopy(remoteEndPoint);
		_receiveCallback = receiveCallback;
		_sendCallback = sendCallback;
		setTraceIdentity(-1, _remoteEndPoint);
		MessagesLS.Msg.TraceVerbose(1000, TraceIdentity);
	}

	internal TcpConnectingSocket(Socket socket)
	{
		if (socket == null)
		{
			throw new ArgumentNullException();
		}
		if (socket.AddressFamily != AddressFamily.InterNetwork || socket.SocketType != SocketType.Stream || socket.ProtocolType != ProtocolType.Tcp)
		{
			throw new ArgumentException();
		}
		_socket = socket;
		_initiallyConnected = true;
		_receiveCallback = receiveCallback;
		_sendCallback = sendCallback;
		int localPort = -1;
		_remoteEndPoint = null;
		try
		{
			if (_socket.LocalEndPoint is IPEndPoint iPEndPoint)
			{
				localPort = iPEndPoint.Port;
			}
			_remoteEndPoint = _socket.RemoteEndPoint as IPEndPoint;
		}
		catch (ObjectDisposedException)
		{
		}
		catch (SocketException)
		{
		}
		setTraceIdentity(localPort, _remoteEndPoint);
		MessagesLS.Msg.TraceVerbose(1000, TraceIdentity);
		MessagesLS.Msg.TraceVerbose(1054, TraceIdentity);
	}

	private void setTraceIdentity(int localPort, IPEndPoint remoteEndPoint)
	{
		string arg = ((localPort < 0) ? "?" : localPort.ToString());
		string arg2 = ((remoteEndPoint != null) ? remoteEndPoint.ToString() : "?");
		string value = $"({arg})@{arg2}";
		Interlocked.Exchange(ref _traceIdentity, value);
	}

	private object getSocketOption(SocketOptionLevel level, SocketOptionName name)
	{
		try
		{
			return _socket.GetSocketOption(level, name);
		}
		catch (ObjectDisposedException inner)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(106, TraceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message), ex);
		}
	}

	private void setSocketOption(SocketOptionLevel level, SocketOptionName name, int val)
	{
		try
		{
			_socket.SetSocketOption(level, name, val);
		}
		catch (ObjectDisposedException inner)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(106, TraceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message), ex);
		}
	}

	public Task ConnectAsync()
	{
		if (_initiallyConnected)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(123, TraceIdentity));
		}
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		try
		{
			_socket.BeginConnect(_remoteEndPoint, connectCallback, taskCompletionSource);
			MessagesLS.Msg.TraceVerbose(1053, TraceIdentity);
		}
		catch (ObjectDisposedException inner)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(106, TraceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		catch (SecurityException inner2)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(124, TraceIdentity), inner2);
		}
		catch (InvalidOperationException inner3)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(124, TraceIdentity), inner3);
		}
		return taskCompletionSource.Task;
	}

	private void connectCallback(IAsyncResult ar)
	{
		TaskCompletionSource<bool> taskCompletionSource = (TaskCompletionSource<bool>)ar.AsyncState;
		try
		{
			_socket.EndConnect(ar);
			if (_socket.LocalEndPoint is IPEndPoint iPEndPoint)
			{
				setTraceIdentity(iPEndPoint.Port, _remoteEndPoint);
			}
			MessagesLS.Msg.TraceVerbose(1054, TraceIdentity);
			taskCompletionSource.TrySetResult(result: true);
		}
		catch (ObjectDisposedException exception)
		{
			taskCompletionSource.TrySetException(exception);
		}
		catch (SocketException ex)
		{
			MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message);
			taskCompletionSource.TrySetException(ex);
		}
	}

	public void Send(byte[] buffer, SocketFlags flags = SocketFlags.None)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		Send(buffer, 0, buffer.Length, flags);
	}

	public void Send(byte[] buffer, int offset, int size, SocketFlags flags = SocketFlags.None)
	{
		checked
		{
			try
			{
				do
				{
					int num = _socket.Send(buffer, offset, size, flags);
					offset += num;
					size -= num;
					if (Tracer.TraceHighFreq)
					{
						MessagesLS.Msg.TraceVerbose(1002, TraceIdentity, num);
					}
				}
				while (size > 0);
			}
			catch (ObjectDisposedException inner)
			{
				throw new TcpSocketException(MessagesLS.Msg.TraceError(106, TraceIdentity), inner);
			}
			catch (SocketException ex)
			{
				throw new TcpSocketException(MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message), ex);
			}
		}
	}

	public Task<bool> SendAsync(byte[] buffer, SocketFlags flags = SocketFlags.None)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		return SendAsync(buffer, 0, buffer.Length, flags);
	}

	public Task<bool> SendAsync(byte[] buffer, int offset, int size, SocketFlags flags = SocketFlags.None)
	{
		SendState sendState = new SendState(new TaskCompletionSource<bool>(), buffer, offset, size, flags);
		try
		{
			_socket.BeginSend(buffer, offset, size, flags, _sendCallback, sendState);
		}
		catch (ObjectDisposedException inner)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(106, TraceIdentity), inner);
		}
		catch (SocketException ex)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message), ex);
		}
		return sendState.Tcs.Task;
	}

	private void sendCallback(IAsyncResult ar)
	{
		SendState sendState = (SendState)ar.AsyncState;
		bool flag = false;
		int num;
		try
		{
			if (IsClosed)
			{
				return;
			}
			num = _socket.EndSend(ar);
			flag = true;
		}
		catch (ObjectDisposedException)
		{
			return;
		}
		catch (SocketException ex2)
		{
			MessagesLS.Msg.TraceError(199, TraceIdentity, ex2.ErrorCode, ex2.Message);
			return;
		}
		finally
		{
			if (!flag)
			{
				sendState.Tcs.TrySetResult(result: false);
				Close();
			}
		}
		if (Tracer.TraceHighFreq)
		{
			MessagesLS.Msg.TraceVerbose(1002, TraceIdentity, num);
		}
		if (sendState.Size > num)
		{
			SendState sendState2 = checked(new SendState(sendState.Tcs, sendState.Buffer, sendState.Offset + num, sendState.Size - num, sendState.Flags));
			flag = false;
			try
			{
				_socket.BeginSend(sendState2.Buffer, sendState2.Offset, sendState2.Size, sendState2.Flags, _sendCallback, sendState2);
				flag = true;
				return;
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			catch (SocketException ex4)
			{
				MessagesLS.Msg.TraceError(199, TraceIdentity, ex4.ErrorCode, ex4.Message);
				return;
			}
			finally
			{
				if (!flag)
				{
					sendState.Tcs.TrySetResult(result: false);
					Close();
				}
			}
		}
		sendState.Tcs.TrySetResult(result: true);
	}

	public Task ReceiveAsync(int maxSize = 1024)
	{
		if (maxSize <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (Interlocked.CompareExchange(ref _receiveAsyncEnabled, 1, 0) != 0)
		{
			throw new TcpSocketException(MessagesLS.Msg.TraceError(125, TraceIdentity));
		}
		return Task.Run(delegate
		{
			bool flag = false;
			byte[] array = new byte[maxSize];
			try
			{
				_socket.BeginReceive(array, 0, maxSize, SocketFlags.None, _receiveCallback, array);
				flag = true;
			}
			catch (ObjectDisposedException inner)
			{
				throw new TcpSocketException(MessagesLS.Msg.TraceError(106, TraceIdentity), inner);
			}
			catch (SocketException ex)
			{
				throw new TcpSocketException(MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message), ex);
			}
			finally
			{
				if (!flag)
				{
					Interlocked.CompareExchange(ref _receiveAsyncEnabled, 0, 1);
				}
			}
			MessagesLS.Msg.TraceVerbose(1003, TraceIdentity);
		});
	}

	private void receiveCallback(IAsyncResult ar)
	{
		if (IsClosed)
		{
			return;
		}
		bool flag = false;
		int num;
		try
		{
			num = _socket.EndReceive(ar);
			if (Tracer.TraceHighFreq)
			{
				MessagesLS.Msg.TraceVerbose(1004, TraceIdentity, num);
			}
			if (num == 0)
			{
				MessagesLS.Msg.TraceVerbose(1056, TraceIdentity);
				return;
			}
			flag = true;
		}
		catch (ObjectDisposedException)
		{
			return;
		}
		catch (SocketException ex2)
		{
			MessagesLS.Msg.TraceError(199, TraceIdentity, ex2.ErrorCode, ex2.Message);
			return;
		}
		finally
		{
			if (!flag)
			{
				Close();
			}
		}
		byte[] array = (byte[])ar.AsyncState;
		byte[] receivedData = ArrayHelper.ArrayCopy(array, 0, num);
		try
		{
			OnRaiseReceivedEvent(new TcpConnectingSocketReceivedEventArgs(receivedData));
		}
		finally
		{
			flag = false;
			try
			{
				_socket.BeginReceive(array, 0, array.Length, SocketFlags.None, _receiveCallback, array);
				flag = true;
			}
			catch (ObjectDisposedException)
			{
			}
			catch (SocketException ex4)
			{
				MessagesLS.Msg.TraceError(199, TraceIdentity, ex4.ErrorCode, ex4.Message);
			}
			finally
			{
				if (!flag)
				{
					Close();
				}
			}
		}
	}

	public void Close(bool reset = false)
	{
		if (Interlocked.CompareExchange(ref _closed, 1, 0) == 1)
		{
			return;
		}
		try
		{
			if (reset)
			{
				_socket.LingerState.LingerTime = 0;
				_socket.LingerState.Enabled = true;
			}
			else
			{
				_socket.Shutdown(SocketShutdown.Both);
			}
		}
		catch (SocketException ex)
		{
			MessagesLS.Msg.TraceError(199, TraceIdentity, ex.ErrorCode, ex.Message);
		}
		catch (ObjectDisposedException)
		{
		}
		_socket.Close();
		MessagesLS.Msg.TraceVerbose(1005, TraceIdentity);
		Task.Run(delegate
		{
			OnRaiseClosedEvent();
		});
	}

	public void Dispose()
	{
		Close();
	}

	private void OnRaiseReceivedEvent(TcpConnectingSocketReceivedEventArgs e)
	{
		this.Received?.Invoke(this, e);
	}

	private void OnRaiseClosedEvent()
	{
		this.Closed?.Invoke(this, EventArgs.Empty);
	}
}
