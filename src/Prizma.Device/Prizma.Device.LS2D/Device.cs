using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class Device : IDisposable, ITraceable
{
	private struct CommandState
	{
		public TaskCompletionSource<CommandResult> Tcs { get; }

		public Timer TimeoutTimer { get; }

		public CommandState(TaskCompletionSource<CommandResult> tcs, Timer timeoutTimer)
		{
			Tcs = tcs;
			TimeoutTimer = timeoutTimer;
		}
	}

	public const int DefaultCommandTimeout = 1000;

	private readonly IStateUpdatable _stateUpdatable;

	private readonly IDeviceTracingLevels _tracingLevels;

	private readonly object _locker = new object();

	private readonly UdpConnector _udpConnector;

	private readonly Dictionary<Command, CommandState> _runningCommands;

	private bool _isClosed;

	public static IEndianConverter EndianConv => EndianConverter.BigEndianConverter;

	public IPEndPoint RemoteIPEndPoint { get; }

	public int CommandTimeout { get; }

	public string Identity { get; }

	public Device(UdpConnector udpConnector, IStateUpdatable stateUpdatable, string identity, int commandTimeout)
		: this(udpConnector, stateUpdatable, identity, commandTimeout, DefaultDeviceTracingLevels.Instance)
	{
	}

	public Device(UdpConnector udpConnector, IStateUpdatable stateUpdatable, string identity, int commandTimeout, IDeviceTracingLevels tracingLevels)
	{
		if (udpConnector == null || stateUpdatable == null || identity == null || tracingLevels == null)
		{
			throw new ArgumentNullException();
		}
		if (commandTimeout < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		CommandTimeout = commandTimeout;
		Identity = identity;
		_runningCommands = new Dictionary<Command, CommandState>();
		RemoteIPEndPoint = udpConnector.RemoteIPEndPoint;
		_udpConnector = udpConnector;
		_stateUpdatable = stateUpdatable;
		_tracingLevels = tracingLevels;
		_udpConnector.Received += UdpConnectorReceived;
	}

	public Task<CommandResult> RunCommand(Command command, Command virtualCommand = null)
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		try
		{
			lock (_locker)
			{
				if (_isClosed || _runningCommands.ContainsKey(command))
				{
					if (!_isClosed)
					{
						MessagesLS.Msg.TraceInformation(2203, Identity, command.Identity, command.Identity);
					}
					taskCompletionSource.TrySetResult(CommandResult.CanceledResult);
					return taskCompletionSource.Task;
				}
				foreach (Command key in _runningCommands.Keys)
				{
					if (key != virtualCommand && !command.IsCompatibleWith(key))
					{
						MessagesLS.Msg.TraceInformation(2203, Identity, command.Identity, key.Identity);
						taskCompletionSource.TrySetResult(CommandResult.CanceledResult);
						return taskCompletionSource.Task;
					}
				}
				_udpConnector.Send(command.RequestData);
				MessagesLS.Msg.Trace(_tracingLevels.SuccessCommands, 2201, Identity, command.Identity);
				Timer timeoutTimer = new Timer(TimerElapsed, command, CommandTimeout, -1);
				_runningCommands.Add(command, new CommandState(taskCompletionSource, timeoutTimer));
			}
		}
		catch (Exception ex)
		{
			MessagesLS.Msg.TraceError(2204, Identity, command.Identity, ex.Message);
			taskCompletionSource.TrySetException(ex);
		}
		return taskCompletionSource.Task;
	}

	private void UdpConnectorReceived(object sender, UdpConnectorReceivedEventArgs e)
	{
		if (!RemoteIPEndPoint.Address.Equals(e.RemoteIPEndPoint.Address))
		{
			return;
		}
		TaskCompletionSource<CommandResult> taskCompletionSource = null;
		Command command = null;
		lock (_locker)
		{
			foreach (Command key in _runningCommands.Keys)
			{
				if (key.IsSuitableResponse(e.ReceivedData))
				{
					command = key;
					break;
				}
			}
			if (command == null)
			{
				if (!_isClosed)
				{
					MessagesLS.Msg.TraceInformation(2205, Identity);
				}
				return;
			}
			if (command.Class == CommandClass.Normal)
			{
				taskCompletionSource = RemoveRunningCommand(command);
			}
		}
		CommandResult commandResult = command.ParseCommandResult(e.ReceivedData);
		switch (command.Class)
		{
		case CommandClass.ReadVideoFrame:
			if (commandResult != null)
			{
				lock (_locker)
				{
					taskCompletionSource = RemoveRunningCommand(command);
				}
				if (taskCompletionSource == null)
				{
					break;
				}
				goto case CommandClass.Normal;
			}
			break;
		case CommandClass.Normal:
			if (commandResult.Succeeded)
			{
				MessagesLS.Msg.Trace(_tracingLevels.SuccessCommands, 2202, Identity, command.Identity);
			}
			else
			{
				MessagesLS.Msg.TraceInformation(2210, Identity, command.Identity);
			}
			taskCompletionSource.TrySetResult(commandResult);
			_stateUpdatable.UpdateState(value: true);
			break;
		}
	}

	private TaskCompletionSource<CommandResult> RemoveRunningCommand(Command command)
	{
		if (!_runningCommands.TryGetValue(command, out var value))
		{
			return null;
		}
		_runningCommands.Remove(command);
		value.TimeoutTimer.Change(-1, -1);
		value.TimeoutTimer.Dispose();
		return value.Tcs;
	}

	private void TimerElapsed(object state)
	{
		Command command;
		TaskCompletionSource<CommandResult> taskCompletionSource;
		lock (_locker)
		{
			command = state as Command;
			if (command == null)
			{
				return;
			}
			taskCompletionSource = RemoveRunningCommand(command);
			if (taskCompletionSource == null)
			{
				return;
			}
		}
		MessagesLS.Msg.Trace(_tracingLevels.TimedOutCommands, 2206, Identity, command.Identity);
		taskCompletionSource.TrySetResult(CommandResult.TimedoutResult);
		_stateUpdatable.UpdateState(value: false);
	}

	public bool InjectVirtualCommand(Command command)
	{
		lock (_locker)
		{
			if (_isClosed)
			{
				return false;
			}
			if (_runningCommands.ContainsKey(command))
			{
				MessagesLS.Msg.TraceInformation(2203, Identity, command.Identity, command.Identity);
				return false;
			}
			foreach (Command key in _runningCommands.Keys)
			{
				if (!command.IsCompatibleWith(key))
				{
					MessagesLS.Msg.TraceInformation(2203, Identity, command.Identity, key.Identity);
					return false;
				}
			}
			_runningCommands.Add(command, default(CommandState));
		}
		return true;
	}

	public bool RemoveVirtualCommand(Command command)
	{
		lock (_locker)
		{
			return _runningCommands.Remove(command);
		}
	}

	public void SetRecvBufferSize(int size)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			if (!_isClosed)
			{
				_udpConnector.SetReceiveBufferSize(size);
			}
		}
	}

	public void Trace(TraceEventType type, int key)
	{
		MessagesLS.Msg.Trace(type, key, Identity);
	}

	public void Trace(TraceEventType type, int key, object arg1)
	{
		MessagesLS.Msg.Trace(type, key, Identity, arg1);
	}

	public void Trace(TraceEventType type, int key, object args1, object args2)
	{
		MessagesLS.Msg.Trace(type, key, Identity, args1, args2);
	}

	public void Dispose()
	{
		Close(disposeConnector: true);
	}

	public UdpConnector Close(bool disposeConnector)
	{
		List<TaskCompletionSource<CommandResult>> list;
		lock (_locker)
		{
			if (_isClosed)
			{
				return null;
			}
			_isClosed = true;
			list = new List<TaskCompletionSource<CommandResult>>(_runningCommands.Count);
			foreach (CommandState value in _runningCommands.Values)
			{
				Timer timeoutTimer = value.TimeoutTimer;
				if (timeoutTimer != null)
				{
					timeoutTimer.Change(-1, -1);
					timeoutTimer.Dispose();
				}
				if (value.Tcs != null)
				{
					list.Add(value.Tcs);
				}
			}
			_runningCommands.Clear();
			_udpConnector.Received -= UdpConnectorReceived;
			if (disposeConnector)
			{
				_udpConnector.Dispose();
			}
		}
		foreach (TaskCompletionSource<CommandResult> item in list)
		{
			item.TrySetResult(CommandResult.CanceledResult);
		}
		if (!disposeConnector)
		{
			return _udpConnector;
		}
		return null;
	}
}
