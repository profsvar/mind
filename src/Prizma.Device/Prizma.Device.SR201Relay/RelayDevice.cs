using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Prizma.Device.SR201Relay;

public sealed class RelayDevice : IDisposable
{
	private const int DataPort = 6722;

	private readonly IPEndPoint _relayEndPoint;

	private readonly int _retries;

	private readonly object _locker = new object();

	private readonly byte[] _buffer;

	private TcpConnectingSocket _socket;

	private TaskCompletionSource<CommandResult> _currentCommandTcs;

	private int _currentRetries;

	private bool _runCommand;

	private bool _isDisposed;

	public RelayDevice(IPAddress relayAddress, int retries = 1)
	{
		_relayEndPoint = new IPEndPoint(relayAddress, 6722);
		if (_relayEndPoint.AddressFamily != AddressFamily.InterNetwork || retries < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_retries = retries;
		_buffer = new byte[2];
	}

	public Task<CommandResult> ReadState()
	{
		return RunCommandWithRetry(0, Relay.All);
	}

	public Task<CommandResult> OpenRelay(Relay relay)
	{
		if (!ValidateRelay(relay))
		{
			throw new ArgumentOutOfRangeException();
		}
		return RunCommandWithRetry(2, relay);
	}

	public Task<CommandResult> CloseRelay(Relay relay)
	{
		if (!ValidateRelay(relay))
		{
			throw new ArgumentOutOfRangeException();
		}
		return RunCommandWithRetry(1, relay);
	}

	private Task<CommandResult> RunCommandWithRetry(int type, Relay relay)
	{
		lock (_locker)
		{
			if (_runCommand)
			{
				return Task.FromResult(CommandResult.CanceledComandResult);
			}
			_runCommand = true;
			_currentRetries = _retries;
		}
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		DoRunCommandWithRetry(type, relay, taskCompletionSource);
		return taskCompletionSource.Task;
	}

	private void DoRunCommandWithRetry(int type, Relay relay, TaskCompletionSource<CommandResult> tcs)
	{
		RunCommand(type, relay).ContinueWith(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion;
			bool flag2;
			lock (_locker)
			{
				_currentRetries = checked(_currentRetries - 1);
				flag2 = _currentRetries >= 0;
				if (flag || !flag2)
				{
					_runCommand = false;
				}
			}
			if (flag)
			{
				tcs.TrySetResult(t.Result);
			}
			else if (flag2)
			{
				DoRunCommandWithRetry(type, relay, tcs);
			}
			else if (t.IsFaulted)
			{
				tcs.TrySetException(t.Exception.InnerExceptions);
			}
			else
			{
				tcs.TrySetResult(CommandResult.CanceledComandResult);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private Task<CommandResult> RunCommand(int type, Relay relay)
	{
		TaskCompletionSource<CommandResult> taskCompletionSource;
		TcpConnectingSocket socket;
		lock (_locker)
		{
			if (_isDisposed)
			{
				return Task.FromResult(CommandResult.CanceledComandResult);
			}
			taskCompletionSource = (_currentCommandTcs = new TaskCompletionSource<CommandResult>());
			socket = _socket;
		}
		if (socket == null)
		{
			CreateSocket().ContinueWith(delegate(Task<TcpConnectingSocket> t)
			{
				if (t.Status == TaskStatus.RanToCompletion)
				{
					t.Result.Received += SocketReceived;
					t.Result.Closed += SocketClosed;
					lock (_locker)
					{
						if (_isDisposed)
						{
							ReleaseSocket(t.Result);
							return;
						}
						_socket = t.Result;
					}
					RunCommand1(t.Result, type, relay);
				}
				else if (t.IsFaulted)
				{
					FailCurrentCommand(t.Exception.InnerExceptions);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			RunCommand1(socket, type, relay);
		}
		return taskCompletionSource.Task;
	}

	private void RunCommand1(TcpConnectingSocket socket, int type, Relay relay)
	{
		try
		{
			_buffer[0] = checked((byte)(48 + type));
			_buffer[1] = RelayToCommandParam(relay);
			socket.Send(_buffer, 0, 2);
		}
		catch (TcpSocketException element)
		{
			FailCurrentCommand(Enumerable.Repeat(element, 1));
		}
	}

	private void FailCurrentCommand(IEnumerable<Exception> exceptions)
	{
		TaskCompletionSource<CommandResult> currentCommandTcs;
		lock (_locker)
		{
			currentCommandTcs = _currentCommandTcs;
			_currentCommandTcs = null;
		}
		currentCommandTcs?.TrySetException(exceptions);
	}

	private Task<TcpConnectingSocket> CreateSocket()
	{
		TcpConnectingSocket socket = new TcpConnectingSocket(_relayEndPoint);
		TaskCompletionSource<TcpConnectingSocket> taskCompletionSource = new TaskCompletionSource<TcpConnectingSocket>();
		try
		{
			CreateSocket1(socket, taskCompletionSource);
		}
		catch (Exception exception)
		{
			taskCompletionSource.TrySetException(exception);
		}
		taskCompletionSource.Task.ContinueWith(delegate(Task<TcpConnectingSocket> t)
		{
			if (t.Status != TaskStatus.RanToCompletion)
			{
				ReleaseSocket(socket);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		return taskCompletionSource.Task;
	}

	private void CreateSocket1(TcpConnectingSocket socket, TaskCompletionSource<TcpConnectingSocket> tcs)
	{
		socket.ConnectAsync().ContinueWith(delegate(Task t)
		{
			if (t.Status == TaskStatus.RanToCompletion)
			{
				CreateSocket2(tcs, socket);
			}
			else if (t.IsFaulted)
			{
				tcs.TrySetException(t.Exception.InnerExceptions);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void CreateSocket2(TaskCompletionSource<TcpConnectingSocket> tcs, TcpConnectingSocket socket)
	{
		socket.ReceiveAsync().ContinueWith(delegate(Task t)
		{
			if (t.Status == TaskStatus.RanToCompletion)
			{
				tcs.TrySetResult(socket);
			}
			else if (t.IsFaulted)
			{
				tcs.TrySetException(t.Exception.InnerExceptions);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void ReleaseSocket(TcpConnectingSocket socket)
	{
		socket.Closed -= SocketClosed;
		socket.Received -= SocketReceived;
		socket.Dispose();
	}

	private void SocketReceived(object sender, TcpConnectingSocketReceivedEventArgs e)
	{
		TaskCompletionSource<CommandResult> currentCommandTcs;
		lock (_locker)
		{
			if (_currentCommandTcs == null || (_socket != null && _socket != (TcpConnectingSocket)sender))
			{
				return;
			}
			currentCommandTcs = _currentCommandTcs;
			_currentCommandTcs = null;
		}
		int state;
		CommandResult result = ((!CommandReplyToState(e.ReceivedData, out state)) ? new CommandResult(succeeded: false) : new CommandResult(succeeded: true, canceled: false, state));
		currentCommandTcs.TrySetResult(result);
	}

	private void SocketClosed(object sender, EventArgs e)
	{
		TcpConnectingSocket tcpConnectingSocket = (TcpConnectingSocket)sender;
		TaskCompletionSource<CommandResult> currentCommandTcs;
		lock (_locker)
		{
			if (_socket != tcpConnectingSocket)
			{
				return;
			}
			_socket = null;
			currentCommandTcs = _currentCommandTcs;
			_currentCommandTcs = null;
		}
		ReleaseSocket(tcpConnectingSocket);
		currentCommandTcs?.TrySetCanceled();
	}

	private static bool ValidateRelay(Relay val)
	{
		if (val >= Relay.All)
		{
			return val <= Relay.Eight;
		}
		return false;
	}

	private static byte RelayToCommandParam(Relay val)
	{
		if (val == Relay.All)
		{
			return 88;
		}
		checked
		{
			val += 48;
			return (byte)val;
		}
	}

	private static bool CommandReplyToState(byte[] val, out int state)
	{
		state = 0;
		if (val.Length != 8)
		{
			return false;
		}
		for (int num = 7; num >= 0; num = checked(num - 1))
		{
			int num2 = checked(val[num] - 48);
			if (((uint)num2 & 0xFFFFFFFEu) != 0)
			{
				return false;
			}
			state <<= 1;
			state |= num2;
		}
		return true;
	}

	public void Dispose()
	{
		TcpConnectingSocket socket;
		TaskCompletionSource<CommandResult> currentCommandTcs;
		lock (_locker)
		{
			if (_isDisposed)
			{
				return;
			}
			_isDisposed = true;
			socket = _socket;
			_socket = null;
			currentCommandTcs = _currentCommandTcs;
		}
		if (socket != null)
		{
			ReleaseSocket(socket);
		}
		currentCommandTcs?.TrySetResult(CommandResult.CanceledComandResult);
	}
}
