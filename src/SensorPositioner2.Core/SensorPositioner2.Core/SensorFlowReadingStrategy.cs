using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class SensorFlowReadingStrategy : LS2DReadingStrategy
{
	private const long WatchdogTimeout = 5000000L;

	private const int WatchdogInterval = 100;

	private readonly SensorParamManager _sensorParamManager;

	private readonly SensorProcessingStrategy _processingStrategy;

	private Task _flowStateChangeTask;

	private Timer _wdTimer;

	private object _wdTimerObject;

	private bool _isLoaded;

	private bool _flowReenable;

	private bool? _flowState;

	private bool? _flowNextState;

	private bool _isActuallyReading;

	private long _lastActive;

	public override StrategyType StrategyType => StrategyType.SensorFlow;

	public SensorFlowReadingStrategy(SuperManager superManager, SensorParamManager sensorParamManager, SensorProcessingStrategy processingStrategy)
		: base(superManager)
	{
		if (sensorParamManager == null || processingStrategy == null)
		{
			throw new ArgumentNullException();
		}
		_sensorParamManager = sensorParamManager;
		_processingStrategy = processingStrategy;
	}

	protected override void StartReading()
	{
		if (_flowStateChangeTask != null)
		{
			_flowNextState = true;
		}
		else if (_flowState != true)
		{
			TaskCompletionSource<bool> stateChangedTcs = PreChangeFlowState();
			ChangeFlowState(state: true, stateChangedTcs);
		}
	}

	protected override void StopReading()
	{
		if (_flowStateChangeTask != null)
		{
			_flowNextState = false;
		}
		else if (_flowState != false)
		{
			OnFlowStop();
			TaskCompletionSource<bool> stateChangedTcs = PreChangeFlowState();
			ChangeFlowState(state: false, stateChangedTcs);
		}
	}

	private TaskCompletionSource<bool> PreChangeFlowState()
	{
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		_flowStateChangeTask = taskCompletionSource.Task;
		_flowState = null;
		_flowReenable = false;
		return taskCompletionSource;
	}

	private void ChangeFlowState(bool state, TaskCompletionSource<bool> stateChangedTcs)
	{
		_superManager.SetProfileFlow(state).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				bool? flag = null;
				lock (_locker)
				{
					if (_isLoaded)
					{
						if (state && _flowReenable && _flowNextState != false)
						{
							flag = true;
						}
						else if (_flowNextState == !state)
						{
							flag = _flowNextState.Value;
						}
					}
					if (!flag.HasValue)
					{
						_flowState = state;
						_flowStateChangeTask = null;
						if (state && _isLoaded)
						{
							OnFlowStart();
						}
					}
					_flowReenable = false;
					_flowNextState = null;
				}
				if (!flag.HasValue)
				{
					stateChangedTcs.TrySetResult(result: true);
				}
				else
				{
					ChangeFlowState(flag.Value, stateChangedTcs);
				}
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					bool? flag2 = null;
					lock (_locker)
					{
						if (_isLoaded)
						{
							flag2 = _flowNextState ?? state;
							_flowReenable = false;
							_flowNextState = null;
						}
						else
						{
							_flowStateChangeTask = null;
						}
					}
					if (!flag2.HasValue)
					{
						stateChangedTcs.TrySetResult(result: true);
					}
					else
					{
						ChangeFlowState(flag2.Value, stateChangedTcs);
					}
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void OnFlowStart()
	{
		if (!_isActuallyReading)
		{
			_isActuallyReading = true;
			_superManager.ProfileFlow += SuperManagerProfileFlow;
			_wdTimerObject = new object();
			_wdTimer = new Timer(WDTimerElapsed, _wdTimerObject, 100, -1);
			Interlocked.Exchange(ref _lastActive, Sys.Instance.LocalSystemContext.Timestamp.Ticks);
		}
	}

	private void OnFlowStop()
	{
		_isActuallyReading = false;
		_superManager.ProfileFlow -= SuperManagerProfileFlow;
		_wdTimerObject = null;
		if (_wdTimer != null)
		{
			_wdTimer.Change(-1, -1);
			_wdTimer.Dispose();
			_wdTimer = null;
		}
	}

	private void WDTimerElapsed(object state)
	{
		TaskCompletionSource<bool> stateChangedTcs = null;
		bool flag;
		lock (_locker)
		{
			if (state != _wdTimerObject || !_isLoaded)
			{
				return;
			}
			flag = checked(Sys.Instance.LocalSystemContext.Timestamp.Ticks - Interlocked.Read(ref _lastActive)) < 5000000;
			if (flag)
			{
				_wdTimer.Change(100, -1);
			}
			else
			{
				OnFlowStop();
				stateChangedTcs = PreChangeFlowState();
			}
		}
		Sys.Instance.ShMem.SensorState = flag;
		if (!flag)
		{
			ChangeFlowState(state: true, stateChangedTcs);
		}
	}

	private void SuperManagerProfileFlow(object sender, ProfileFlowEventArgs e)
	{
		TimeSpan timestamp = Sys.Instance.LocalSystemContext.Timestamp;
		Interlocked.Exchange(ref _lastActive, timestamp.Ticks);
		_processingStrategy.Process(e.Profile, e.Profile.Timestamp, timestamp);
	}

	private void SuperManagerProfileFlowOptionsChanged(object sender, EventArgs e)
	{
		lock (_locker)
		{
			if (_isLoaded && _flowStateChangeTask == null && _flowState == true)
			{
				TaskCompletionSource<bool> stateChangedTcs = PreChangeFlowState();
				ChangeFlowState(state: true, stateChangedTcs);
			}
			else
			{
				_flowReenable = true;
			}
		}
	}

	public override Task Load(CancellationToken cToken)
	{
		lock (_locker)
		{
			_isLoaded = true;
			_flowState = (_flowNextState = null);
			_flowStateChangeTask = null;
			_flowReenable = false;
			_superManager.ProfileFlowOptionsChanged += SuperManagerProfileFlowOptionsChanged;
		}
		List<Task> tasks = new List<Task>();
		RectangleInt videoFrameRegion = Sys.Instance.ShMem.DefaultSensorSettings.VideoFrameRegion;
		tasks.Add(_sensorParamManager.TakeControl(SensorParamType.Exposure));
		tasks.Add(_sensorParamManager.TakeControl(SensorParamType.LaserState));
		tasks.Add(_sensorParamManager.TakeControlWithSingleParam(SensorParamType.VideoFrameRegion, videoFrameRegion));
		tasks.Add(_sensorParamManager.TakeControlWithSingleParam(SensorParamType.Smoothing, true));
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		LS2DUtils.RunCommandWithRetry(_superManager.SetProfileFlow, param: false, taskCompletionSource, cToken);
		TaskCompletionSource<bool> resultTcs = new TaskCompletionSource<bool>();
		taskCompletionSource.Task.ContinueWith(delegate
		{
			Task.WhenAll(tasks).ContinueWith(delegate
			{
			}, cToken, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default).ContinueWith(delegate
			{
				resultTcs.TrySetResult(result: true);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}, TaskContinuationOptions.ExecuteSynchronously);
		return resultTcs.Task;
	}

	public override Task Unload()
	{
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		Task flowStateChangeTask;
		bool? flowState;
		lock (_locker)
		{
			_isLoaded = false;
			flowStateChangeTask = _flowStateChangeTask;
			flowState = _flowState;
			OnFlowStop();
			_superManager.ProfileFlowOptionsChanged -= SuperManagerProfileFlowOptionsChanged;
		}
		Unload1(flowStateChangeTask, flowState, taskCompletionSource);
		return taskCompletionSource.Task;
	}

	private void Unload1(Task flowStateChangeTask, bool? flowState, TaskCompletionSource<bool> tcs)
	{
		if (flowStateChangeTask != null)
		{
			flowStateChangeTask.ContinueWith(delegate
			{
				bool? flowState2;
				lock (_locker)
				{
					flowState2 = _flowState;
				}
				Unload2(flowState2, tcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			Unload2(flowState, tcs);
		}
	}

	private void Unload2(bool? flowState, TaskCompletionSource<bool> tcs)
	{
		if (flowState != false)
		{
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			ChangeFlowState(state: false, taskCompletionSource);
			taskCompletionSource.Task.ContinueWith(delegate
			{
				Unload3(tcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			Unload3(tcs);
		}
	}

	private void Unload3(TaskCompletionSource<bool> tcs)
	{
		_processingStrategy.FinishPendingProcesses().ContinueWith(delegate(Task t, object s)
		{
			((TaskCompletionSource<bool>)s).TrySetResult(result: true);
		}, tcs, TaskContinuationOptions.ExecuteSynchronously);
	}
}
