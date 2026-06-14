using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class MotorPCBDevice : IDisposable
{
	private sealed class RunParam
	{
		public MotorSwitch Switch { get; }

		public int TargetPos { get; set; }

		public TaskCompletionSource<CommandResult> Tcs { get; set; }

		public bool IsRunning { get; set; }

		public bool IsSendingCommand { get; set; }

		public RunParam(MotorSwitch sw)
		{
			Switch = sw;
		}
	}

	internal const int MotorsNumber = 3;

	internal const int FlowWatchdogInterval = 200;

	internal const long FlowWatchdogTimeout = 500L;

	private readonly Device _device;

	private readonly CommonDevice _commonDevice;

	private readonly IStateUpdatable _stateUpdatable;

	private readonly ReadMotorStateFlowCmd _readMotorStateFlowCmd;

	private readonly object _locker = new object();

	private readonly RunParam[] _runParam;

	private Device _flowDevice;

	private int _flowRecvBufferSize;

	private int _flowWatchdogInterval;

	private long _flowWatchdogTimeout;

	private Timer _flowWatchdogTimer;

	private object _flowWatchdogObject;

	private bool _flowWatchdogActive;

	private bool _flowState;

	private bool _pendingFlowChange;

	private bool _isClosed;

	public event InternalMotorStateFlowEventHandler MotorStateFlow;

	public MotorPCBDevice(CommonDevice commonDevice, IStateUpdatable stateUpdatable)
	{
		if (commonDevice == null || stateUpdatable == null)
		{
			throw new ArgumentNullException();
		}
		_commonDevice = commonDevice;
		_device = commonDevice.GetDevice();
		_stateUpdatable = stateUpdatable;
		_runParam = new RunParam[3]
		{
			new RunParam(MotorSwitch.Motor1),
			new RunParam(MotorSwitch.Motor2),
			new RunParam(MotorSwitch.Motor3)
		};
		_flowRecvBufferSize = -1;
		_flowWatchdogInterval = 200;
		_flowWatchdogTimeout = 500L;
		_readMotorStateFlowCmd = new ReadMotorStateFlowCmd(MotorStateFlowAction);
	}

	public Task<CommandResult> SetMotorPosition(MotorSwitch motor, int? position, int? encPosition)
	{
		SetMotorPositionCmd command = new SetMotorPositionCmd(motor, position, encPosition);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> SetMotorRunControl(bool enabled)
	{
		SetMotorRunControlCmd instance = SetMotorRunControlCmd.GetInstance(enabled);
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> ReadMotorSettings()
	{
		ReadMotorSettingsCmd instance = ReadMotorSettingsCmd.Instance;
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> SetMotorAccelSpeed(MotorSwitch motor, uint? speed, uint? acceleration)
	{
		SetMotorAccelSpeedCmd command = new SetMotorAccelSpeedCmd(motor, speed, acceleration);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> StopMotor()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		MessagesLS.Msg.TraceInformation(2241, _device.Identity);
		if (_device.InjectVirtualCommand(StopMotorCmd.Instance))
		{
			SetMotorRunControlCmd instance = SetMotorRunControlCmd.GetInstance(state: false);
			_device.RunCommand(instance, StopMotorCmd.Instance).ContinueWith(delegate(Task<CommandResult> t)
			{
				if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
				{
					StopMotor1(resultTcs);
				}
				else
				{
					_device.RemoveVirtualCommand(StopMotorCmd.Instance);
					AsyncHelper.PropagateTaskStatus(t, resultTcs);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			resultTcs.TrySetResult(CommandResult.CanceledResult);
		}
		return resultTcs.Task;
	}

	private void StopMotor1(TaskCompletionSource<CommandResult> tcs)
	{
		SetMotorRunControlCmd instance = SetMotorRunControlCmd.GetInstance(state: true);
		_device.RunCommand(instance, StopMotorCmd.Instance).ContinueWith(delegate(Task<CommandResult> t)
		{
			_device.RemoveVirtualCommand(StopMotorCmd.Instance);
			AsyncHelper.PropagateTaskStatus(t, tcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public Task<CommandResult> ReadMotorState()
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed)
			{
				taskCompletionSource.TrySetResult(CommandResult.CanceledResult);
				return taskCompletionSource.Task;
			}
			if (_flowDevice == null && !_commonDevice.TryCreateDevice(out _flowDevice, _flowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, taskCompletionSource))
			{
				return taskCompletionSource.Task;
			}
			return _flowDevice.RunCommand(ReadMotorStateCmd.Instance);
		}
	}

	public Task<CommandResult> SetMotorStateFlowOn()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed || _pendingFlowChange)
			{
				TraceIncompatibleStateFlow();
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			if (_flowDevice == null && !_commonDevice.TryCreateDevice(out _flowDevice, _flowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			if (!_flowState && !_flowDevice.InjectVirtualCommand(_readMotorStateFlowCmd))
			{
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			_pendingFlowChange = true;
			_flowDevice.RunCommand(SetMotorFlowStateCmd.InstanceEnable).ContinueWith(delegate(Task<CommandResult> t)
			{
				lock (_locker)
				{
					if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
					{
						if (!_flowState && !_isClosed)
						{
							MessagesLS.Msg.TraceInformation(2236, _device.Identity);
							_flowWatchdogObject = new object();
							_flowWatchdogActive = false;
							_flowWatchdogTimer = new Timer(WatchdogTimerElapsed, _flowWatchdogObject, _flowWatchdogInterval, -1);
							_flowState = true;
						}
					}
					else if (!_flowState)
					{
						_flowDevice.RemoveVirtualCommand(_readMotorStateFlowCmd);
					}
					_pendingFlowChange = false;
				}
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		return resultTcs.Task;
	}

	private void WatchdogTimerElapsed(object state)
	{
		lock (_locker)
		{
			if (!_flowState || state != _flowWatchdogObject || _isClosed)
			{
				return;
			}
			if (_readMotorStateFlowCmd.TimeSinceLastPart < _flowWatchdogTimeout && !_flowWatchdogActive)
			{
				_flowWatchdogTimer.Change(_flowWatchdogInterval, -1);
				return;
			}
			_flowWatchdogActive = true;
			SetMotorStateFlowOn().ContinueWith(delegate(Task<CommandResult> t)
			{
				lock (_locker)
				{
					if (_flowState && state == _flowWatchdogObject && !_isClosed)
					{
						_flowWatchdogActive = t.Status != TaskStatus.RanToCompletion || !t.Result.Succeeded;
						_flowWatchdogTimer.Change(_flowWatchdogInterval, -1);
					}
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
	}

	private void TraceIncompatibleStateFlow()
	{
		if (_pendingFlowChange)
		{
			string identity = SetMotorFlowStateCmd.InstanceEnable.Identity;
			MessagesLS.Msg.TraceInformation(2203, _device.Identity, identity, identity);
		}
	}

	public Task<CommandResult> SetMotorStateFlowOff()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed || _pendingFlowChange)
			{
				TraceIncompatibleStateFlow();
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			RunParam[] runParam = _runParam;
			for (int i = 0; i < runParam.Length; i++)
			{
				if (runParam[i].IsRunning)
				{
					MessagesLS.Msg.TraceInformation(2238, _device.Identity);
					resultTcs.TrySetResult(CommandResult.CanceledResult);
					return resultTcs.Task;
				}
			}
			if (_flowDevice == null && !_commonDevice.TryCreateDevice(out _flowDevice, _flowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			if (_flowState)
			{
				MessagesLS.Msg.TraceInformation(2237, _device.Identity);
				_flowState = false;
				DisposeWatchdogTimer();
			}
			_pendingFlowChange = true;
			_flowDevice.RunCommand(SetMotorFlowStateCmd.InstanceDisable).ContinueWith(delegate(Task<CommandResult> t)
			{
				lock (_locker)
				{
					_flowDevice.RemoveVirtualCommand(_readMotorStateFlowCmd);
					_pendingFlowChange = false;
				}
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		return resultTcs.Task;
	}

	public Task<CommandResult> RunMotor(MotorSwitch motor, int targetPosition)
	{
		if (motor < MotorSwitch.Motor1 || motor > MotorSwitch.Motor3)
		{
			throw new ArgumentOutOfRangeException();
		}
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		TaskCompletionSource<CommandResult> taskCompletionSource2 = null;
		bool isSendingCommand;
		lock (_locker)
		{
			RunParam runParam = _runParam[(int)motor];
			if (_isClosed || !_flowState || (!runParam.IsRunning && !_device.InjectVirtualCommand(RunningMotorCmd.GetInstance(motor))))
			{
				if (!_flowState)
				{
					MessagesLS.Msg.TraceInformation(2239, _device.Identity);
				}
				taskCompletionSource.TrySetResult(CommandResult.CanceledResult);
				return taskCompletionSource.Task;
			}
			if (runParam.IsRunning)
			{
				taskCompletionSource2 = runParam.Tcs;
			}
			runParam.TargetPos = targetPosition;
			runParam.Tcs = taskCompletionSource;
			runParam.IsRunning = true;
			isSendingCommand = runParam.IsSendingCommand;
			runParam.IsSendingCommand = true;
		}
		taskCompletionSource2?.TrySetResult(RunMotorCmdResult.RepositionedResult);
		if (!isSendingCommand)
		{
			DoRunCommand(motor, targetPosition, taskCompletionSource);
		}
		return taskCompletionSource.Task;
	}

	private void DoRunCommand(MotorSwitch motor, int targetPosition, TaskCompletionSource<CommandResult> tcs)
	{
		MessagesLS.Msg.TraceInformation(2240, _device.Identity, (int)checked(motor + 1));
		RunMotorCmd command = new RunMotorCmd(motor, targetPosition);
		_device.RunCommand(command).ContinueWith(delegate(Task<CommandResult> t)
		{
			int targetPosition2 = 0;
			TaskCompletionSource<CommandResult> tcs2 = null;
			bool flag;
			lock (_locker)
			{
				if (_isClosed)
				{
					return;
				}
				RunParam runParam = _runParam[(int)motor];
				flag = tcs != runParam.Tcs;
				if (flag)
				{
					targetPosition2 = runParam.TargetPos;
					tcs2 = runParam.Tcs;
				}
				else
				{
					runParam.IsSendingCommand = false;
				}
			}
			if (flag)
			{
				DoRunCommand(motor, targetPosition2, tcs2);
			}
			else if (t.Status != TaskStatus.RanToCompletion || !t.Result.Succeeded)
			{
				AsyncHelper.PropagateTaskStatus(t, tcs);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void MotorStateFlowAction(MotorPCBState state)
	{
		this.MotorStateFlow?.Invoke(state);
		Dictionary<TaskCompletionSource<CommandResult>, bool> dictionary = null;
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			for (int i = 0; i < 3; i = checked(i + 1))
			{
				RunParam runParam = _runParam[i];
				if (!runParam.IsRunning)
				{
					continue;
				}
				MotorState motorState = state.GetMotorState(runParam.Switch);
				if (!motorState.IsRunning && !runParam.IsSendingCommand)
				{
					RunningMotorCmd instance = RunningMotorCmd.GetInstance(runParam.Switch);
					_device.RemoveVirtualCommand(instance);
					runParam.IsRunning = false;
					if (dictionary == null)
					{
						dictionary = new Dictionary<TaskCompletionSource<CommandResult>, bool>(3);
					}
					dictionary.Add(runParam.Tcs, runParam.TargetPos == motorState.Position);
					if (runParam.TargetPos == motorState.Position)
					{
						MessagesLS.Msg.TraceInformation(2242, _device.Identity, (int)checked(runParam.Switch + 1));
					}
					else
					{
						MessagesLS.Msg.TraceInformation(2243, _device.Identity, (int)checked(runParam.Switch + 1));
					}
				}
			}
		}
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<TaskCompletionSource<CommandResult>, bool> item in dictionary)
		{
			CommandResult result = (item.Value ? RunMotorCmdResult.TargetReachedResult : CommandResult.ErrorResult);
			item.Key.TrySetResult(result);
		}
	}

	public void SetFlowRecvBufferSize(int size)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			_flowRecvBufferSize = size;
			_flowDevice?.SetRecvBufferSize(size);
		}
	}

	public void SetFlowWatchdogParam(int interval, long timeout)
	{
		if (interval <= 0 || timeout <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			_flowWatchdogInterval = interval;
			_flowWatchdogTimeout = timeout;
		}
	}

	public void Dispose()
	{
		List<TaskCompletionSource<CommandResult>> list;
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			_isClosed = true;
			_flowDevice?.Dispose();
			DisposeWatchdogTimer();
			list = new List<TaskCompletionSource<CommandResult>>(3);
			RunParam[] runParam = _runParam;
			foreach (RunParam runParam2 in runParam)
			{
				if (runParam2.IsRunning)
				{
					list.Add(runParam2.Tcs);
				}
			}
		}
		foreach (TaskCompletionSource<CommandResult> item in list)
		{
			item.TrySetResult(CommandResult.CanceledResult);
		}
	}

	private void DisposeWatchdogTimer()
	{
		_flowWatchdogObject = null;
		if (_flowWatchdogTimer != null)
		{
			_flowWatchdogTimer.Change(-1, -1);
			_flowWatchdogTimer.Dispose();
			_flowWatchdogTimer = null;
		}
	}
}
