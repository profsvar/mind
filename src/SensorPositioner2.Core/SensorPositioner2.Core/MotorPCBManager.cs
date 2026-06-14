using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class MotorPCBManager : IAsyncClosable, IDisposable
{
	private const int SyncTimestampPackets = 4;

	private const long WatchdogTimeout = 500L;

	private const int WatchdogInterval = 100;

	private readonly MotorPCBConfig _config;

	private readonly Task<CommandResult> _cachedNoDeviceTask;

	private readonly TaskCompletionSource<bool> _closeTcs;

	private readonly uint _timeSyncDeviceIP;

	private readonly object _locker = new object();

	private readonly Detector _detector;

	private Timer _timeSyncTimer;

	private object _timeSyncTimerObject;

	private CancellationTokenSource _openMotorCts;

	private bool _currentState;

	private bool _isStateChanging;

	private bool? _nextState;

	private bool _isClosed;

	private MotorPCB _motorPCB;

	private MotorPCB _motorPCBInternal;

	private MotorPCB MotorPCB => Interlocked.CompareExchange(ref _motorPCB, null, null);

	private MotorPCB MotorPCBInternal => Interlocked.CompareExchange(ref _motorPCBInternal, null, null);

	public event MotorStateFlowEventHandler MotorStateFlow;

	public MotorPCBManager(MotorPCBConfig config, IPAddress timeSyncDeviceIP)
	{
		if (config == null || timeSyncDeviceIP == null)
		{
			throw new ArgumentNullException();
		}
		_config = config;
		_timeSyncDeviceIP = NetHelper.ToUIntAddress(timeSyncDeviceIP);
		_detector = new Detector(config.ReceiveTimeout);
		_cachedNoDeviceTask = AsyncHelper.GetTaskFromResult(CommandResult.CanceledResult);
		_closeTcs = new TaskCompletionSource<bool>();
	}

	public void SetEnabledState(bool state)
	{
		if (state)
		{
			OpenMotorPCB();
		}
		else
		{
			CloseMotorPCB();
		}
	}

	private void OpenMotorPCB()
	{
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			if (_isStateChanging)
			{
				if (_currentState || _nextState.HasValue)
				{
					_nextState = true;
				}
				return;
			}
			if (_currentState)
			{
				return;
			}
			_isStateChanging = true;
			_nextState = null;
		}
		OpenMotorPCB1();
	}

	private void OpenMotorPCB1()
	{
		CancellationToken cToken;
		Task<ILS2D> task;
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			_openMotorCts = new CancellationTokenSource();
			cToken = _openMotorCts.Token;
			task = _detector.Detect(cToken, _config.MotorEndPoint, _config.DetectTimeout);
		}
		task.ContinueWith(delegate(Task<ILS2D> t)
		{
			bool flag;
			lock (_locker)
			{
				if (t.Status == TaskStatus.RanToCompletion)
				{
					if (_isClosed)
					{
						t.Result.Dispose();
						return;
					}
					if (!(t.Result is MotorPCB motorPCB))
					{
						MessagesSP.Msg.TraceWarning(214);
						t.Result.Dispose();
						flag = false;
					}
					else
					{
						motorPCB.SetFlowWatchdogParam(100, 500L);
						Interlocked.Exchange(ref _motorPCBInternal, motorPCB);
						flag = true;
					}
				}
				else
				{
					if (_isClosed)
					{
						return;
					}
					flag = false;
				}
				if (!flag)
				{
					_openMotorCts.Dispose();
					_openMotorCts = null;
					if (_nextState != true)
					{
						_isStateChanging = false;
						_nextState = null;
						return;
					}
					_nextState = null;
				}
			}
			if (flag)
			{
				Sys.Instance.ShMem.MotorPCBState = true;
				MotorPCBInternal.StateChanged += MotorStateChanged;
				OpenMotorPCB2(cToken);
			}
			else
			{
				OpenMotorPCB1();
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void OpenMotorPCB2(CancellationToken cToken)
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		LS2DUtils.RunCommandWithRetry(StopInternal, taskCompletionSource, cToken);
		TaskCompletionSource<CommandResult> resetDelayEncoderTcs = new TaskCompletionSource<CommandResult>();
		taskCompletionSource.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				if (_config.DelayConfig.IsEnabled)
				{
					LS2DUtils.RunCommandWithRetry(ResetEncoderInternal, _config.DelayConfig.EncoderSwitch, resetDelayEncoderTcs, cToken);
				}
				else
				{
					resetDelayEncoderTcs.TrySetResult(CommandResult.SucceededResult);
				}
			}
			else
			{
				resetDelayEncoderTcs.TrySetResult(CommandResult.CanceledResult);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		TaskCompletionSource<CommandResult> syncTimestampTcs = new TaskCompletionSource<CommandResult>();
		resetDelayEncoderTcs.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				LS2DUtils.RunCommandWithRetry(SyncTimestampInternal, syncTimestampTcs, cToken);
			}
			else
			{
				syncTimestampTcs.TrySetResult(CommandResult.CanceledResult);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		TaskCompletionSource<CommandResult> flowOnTcs = new TaskCompletionSource<CommandResult>();
		syncTimestampTcs.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				lock (_locker)
				{
					if (!_isClosed)
					{
						_timeSyncTimerObject = new object();
						_timeSyncTimer = new Timer(TimeSyncTimerElapsed, _timeSyncTimerObject, _config.TimeSyncInterval, -1);
					}
				}
				LS2DUtils.RunCommandWithRetry(MotorStateFlowOnInternal, flowOnTcs, cToken);
			}
			else
			{
				flowOnTcs.TrySetResult(CommandResult.CanceledResult);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		flowOnTcs.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			lock (_locker)
			{
				_currentState = true;
				DisposeOpenMotorCts(signal: false);
				if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded && !_nextState.HasValue && !_isClosed)
				{
					_isStateChanging = false;
					_nextState = null;
					MotorPCBInternal.MotorStateFlow += InternalMotorStateFlow;
					Interlocked.Exchange(ref _motorPCB, MotorPCBInternal);
					return;
				}
				if (_nextState == false)
				{
					_nextState = null;
				}
			}
			CloseMotorPCB1();
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void TimeSyncTimerElapsed(object state)
	{
		MotorPCB motorPCBInternal;
		lock (_locker)
		{
			if (_isClosed || state != _timeSyncTimerObject)
			{
				return;
			}
			motorPCBInternal = MotorPCBInternal;
		}
		motorPCBInternal.SyncTimestamp(_timeSyncDeviceIP, CancellationToken.None, 4).ContinueWith(delegate(Task<CommandResult> t, object s)
		{
			lock (_locker)
			{
				if (s == _timeSyncTimerObject)
				{
					_timeSyncTimer.Change(_config.TimeSyncInterval, -1);
				}
			}
		}, state, TaskContinuationOptions.ExecuteSynchronously);
	}

	public Task<CommandResult> SyncTimestampWithRetry()
	{
		MotorPCB motorPCB = MotorPCB;
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		if (motorPCB == null)
		{
			taskCompletionSource.TrySetCanceled();
		}
		else
		{
			SyncTimestampWithRetry1(motorPCB, taskCompletionSource);
		}
		return taskCompletionSource.Task;
	}

	private void SyncTimestampWithRetry1(MotorPCB motorPCB, TaskCompletionSource<CommandResult> tcs)
	{
		if (MotorPCB != motorPCB)
		{
			tcs.TrySetCanceled();
			return;
		}
		motorPCB.SyncTimestamp(_timeSyncDeviceIP, CancellationToken.None, 4).ContinueWith(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion;
			if (flag && t.Result.Succeeded)
			{
				tcs.TrySetResult(t.Result);
			}
			else if (flag && t.Result.Timedout)
			{
				SyncTimestampWithRetry1(motorPCB, tcs);
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					SyncTimestampWithRetry1(motorPCB, tcs);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void MotorStateChanged(object sender, EventArgs e)
	{
		MotorPCB motorPCBInternal = MotorPCBInternal;
		if (motorPCBInternal != null)
		{
			Sys.Instance.ShMem.MotorPCBState = motorPCBInternal.CurrentState;
		}
	}

	private void InternalMotorStateFlow(object sender, MotorStateFlowEventArgs args)
	{
		this.MotorStateFlow?.Invoke(this, args);
	}

	private void CloseMotorPCB()
	{
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			if (_isStateChanging)
			{
				_nextState = (_currentState ? null : new bool?(false));
				_openMotorCts?.Cancel();
				return;
			}
			if (!_currentState)
			{
				return;
			}
			_isStateChanging = true;
			_nextState = null;
		}
		CloseMotorPCB1();
	}

	private void CloseMotorPCB1()
	{
		Interlocked.Exchange(ref _motorPCB, null);
		MotorPCBInternal.StateChanged -= MotorStateChanged;
		lock (_locker)
		{
			DisposeTimeSyncTimer();
		}
		MotorPCBInternal.SetMotorRunControl(enabled: false).ContinueWith(delegate
		{
			CloseMotorPCB2();
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void CloseMotorPCB2()
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		LS2DUtils.RunCommandWithRetry(MotorStateFlowOffInternal, taskCompletionSource, 3);
		taskCompletionSource.Task.ContinueWith(delegate
		{
			Sys.Instance.ShMem.MotorPCBState = false;
			bool isClosed;
			lock (_locker)
			{
				_currentState = false;
				DisposeMotorPCBInternal();
				if (_nextState != true && !_isClosed)
				{
					_nextState = null;
					_isStateChanging = false;
					return;
				}
				isClosed = _isClosed;
				_nextState = null;
			}
			if (isClosed)
			{
				_closeTcs.TrySetResult(result: true);
			}
			else
			{
				OpenMotorPCB1();
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public Task<CommandResult> SetTargetHPosition(int position)
	{
		return MotorPCB?.RunMotor(_config.HMotorConfig.Motor, position) ?? _cachedNoDeviceTask;
	}

	public Task<CommandResult> SetTargetVPosition(int position)
	{
		return MotorPCB?.RunMotor(_config.VMotorConfig.Motor, position) ?? _cachedNoDeviceTask;
	}

	public Task<CommandResult> SetMotorRunControl(bool enabled)
	{
		return MotorPCB?.SetMotorRunControl(enabled) ?? _cachedNoDeviceTask;
	}

	public Task<CommandResult> Stop()
	{
		return MotorPCB?.StopMotor() ?? _cachedNoDeviceTask;
	}

	public Task<CommandResult> ResetTimestamp()
	{
		return MotorPCB?.ResetTimestamp() ?? _cachedNoDeviceTask;
	}

	private Task<CommandResult> StopInternal()
	{
		return MotorPCBInternal?.StopMotor() ?? _cachedNoDeviceTask;
	}

	private Task<CommandResult> SyncTimestampInternal()
	{
		return MotorPCBInternal?.SyncTimestamp(_timeSyncDeviceIP, CancellationToken.None, 4) ?? _cachedNoDeviceTask;
	}

	private Task<CommandResult> MotorStateFlowOnInternal()
	{
		return MotorPCBInternal?.SetMotorStateFlowOn() ?? _cachedNoDeviceTask;
	}

	private Task<CommandResult> MotorStateFlowOffInternal()
	{
		return MotorPCBInternal?.SetMotorStateFlowOff() ?? _cachedNoDeviceTask;
	}

	private Task<CommandResult> ResetEncoderInternal(MotorSwitch encoderSwitch)
	{
		return MotorPCBInternal?.SetMotorPosition(encoderSwitch, null, 0) ?? _cachedNoDeviceTask;
	}

	public void Dispose()
	{
		Close();
	}

	public Task Close()
	{
		bool flag = false;
		lock (_locker)
		{
			if (_isClosed)
			{
				return AsyncHelper.TaskCompletedFalse;
			}
			_isClosed = true;
			Interlocked.Exchange(ref _motorPCB, null);
			_detector.Close();
			DisposeOpenMotorCts(signal: true);
			if (!_currentState && (!_isStateChanging || MotorPCBInternal == null))
			{
				_closeTcs.TrySetResult(result: true);
			}
			else if (_currentState && !_isStateChanging)
			{
				_isStateChanging = true;
				flag = true;
			}
		}
		if (flag)
		{
			CloseMotorPCB1();
		}
		return _closeTcs.Task;
	}

	private void DisposeMotorPCBInternal()
	{
		MotorPCB motorPCB = Interlocked.Exchange(ref _motorPCBInternal, null);
		if (motorPCB != null)
		{
			motorPCB.MotorStateFlow -= InternalMotorStateFlow;
			motorPCB.Dispose();
		}
	}

	private void DisposeTimeSyncTimer()
	{
		_timeSyncTimerObject = null;
		if (_timeSyncTimer != null)
		{
			_timeSyncTimer.Change(-1, -1);
			_timeSyncTimer.Dispose();
			_timeSyncTimer = null;
		}
	}

	private void DisposeOpenMotorCts(bool signal)
	{
		if (_openMotorCts != null)
		{
			if (signal)
			{
				_openMotorCts.Cancel();
			}
			_openMotorCts.Dispose();
			_openMotorCts = null;
		}
	}
}
