using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class CameraReadingStrategy2 : LS2DReadingStrategy
{
	private const long WatchdogTimeout = 15000000L;

	private const int WatchdogInterval = 500;

	private readonly SensorParamManager _sensorParamManager;

	private readonly CameraProcessingStrategy _processingStrategy;

	private Task _flowStateChangeTask;

	private Timer _wdTimer;

	private object _wdTimerObject;

	private bool _isLoaded;

	private bool? _flowState;

	private bool? _flowNextState;

	private long _lastActive;

	public override StrategyType StrategyType => StrategyType.Camera;

	public CameraReadingStrategy2(SuperManager superManager, SensorParamManager sensorParamManager, CameraProcessingStrategy processingStrategy)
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
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			_flowStateChangeTask = taskCompletionSource.Task;
			_flowState = null;
			ChangeFlowState(state: true, taskCompletionSource);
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
			StopWDTimer();
			_superManager.VideoFrameFlow -= SuperManagerVideoFrameFlow;
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			_flowStateChangeTask = taskCompletionSource.Task;
			_flowState = null;
			ChangeFlowState(state: false, taskCompletionSource);
		}
	}

	private void ChangeFlowState(bool state, TaskCompletionSource<bool> stateChangedTcs)
	{
		_superManager.SetVideoFrameFlow(state).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				bool flag = false;
				lock (_locker)
				{
					if (!_flowNextState.HasValue || _flowNextState.Value == state || !_isLoaded)
					{
						_flowState = state;
						_flowNextState = null;
						_flowStateChangeTask = null;
						if (state && _isLoaded)
						{
							_superManager.VideoFrameFlow += SuperManagerVideoFrameFlow;
							Interlocked.Exchange(ref _lastActive, Sys.Instance.LocalSystemContext.Timestamp.Ticks);
							_wdTimerObject = new object();
							_wdTimer = new Timer(WDTimerElapsed, _wdTimerObject, 500, -1);
						}
						flag = true;
					}
					else
					{
						_flowNextState = null;
					}
				}
				if (flag)
				{
					stateChangedTcs.TrySetResult(result: true);
				}
				else
				{
					ChangeFlowState(!state, stateChangedTcs);
				}
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					bool flag2 = false;
					bool state2 = false;
					lock (_locker)
					{
						if (_isLoaded)
						{
							state2 = _flowNextState ?? state;
							_flowNextState = null;
						}
						else
						{
							_flowStateChangeTask = null;
							flag2 = true;
						}
					}
					if (flag2)
					{
						stateChangedTcs.TrySetResult(result: true);
					}
					else
					{
						ChangeFlowState(state2, stateChangedTcs);
					}
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.RunContinuationsAsynchronously);
	}

	private void WDTimerElapsed(object state)
	{
		TaskCompletionSource<bool> taskCompletionSource = null;
		bool flag;
		lock (_locker)
		{
			if (state != _wdTimerObject || !_isLoaded)
			{
				return;
			}
			flag = checked(Sys.Instance.LocalSystemContext.Timestamp.Ticks - Interlocked.Read(ref _lastActive)) < 15000000;
			if (flag)
			{
				_wdTimer.Change(500, -1);
			}
			else
			{
				StopWDTimer();
				_superManager.VideoFrameFlow -= SuperManagerVideoFrameFlow;
				taskCompletionSource = new TaskCompletionSource<bool>();
				_flowStateChangeTask = taskCompletionSource.Task;
				_flowState = null;
			}
		}
		Sys.Instance.ShMem.SensorState = flag;
		if (!flag)
		{
			ChangeFlowState(state: true, taskCompletionSource);
		}
	}

	private void StopWDTimer()
	{
		_wdTimerObject = null;
		if (_wdTimer != null)
		{
			_wdTimer.Change(-1, -1);
			_wdTimer.Dispose();
			_wdTimer = null;
		}
	}

	private void SuperManagerVideoFrameFlow(object sender, VideoFrameFlowEventArgs args)
	{
		TimeSpan timestamp = Sys.Instance.LocalSystemContext.Timestamp;
		Interlocked.Exchange(ref _lastActive, Sys.Instance.LocalSystemContext.Timestamp.Ticks);
		_processingStrategy.Process(args.VideoFrame, timestamp);
	}

	public override Task Load(CancellationToken cToken)
	{
		lock (_locker)
		{
			_isLoaded = true;
			_flowState = (_flowNextState = null);
			_flowStateChangeTask = null;
		}
		List<Task> tasks = new List<Task>();
		tasks.Add(_sensorParamManager.TakeControl(SensorParamType.Exposure));
		tasks.Add(_sensorParamManager.TakeControl(SensorParamType.VideoFrameRegion));
		tasks.Add(_sensorParamManager.TakeControlWithSingleParam(SensorParamType.Smoothing, false));
		tasks.Add(_sensorParamManager.ReleaseControl(SensorParamType.LaserState));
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
			StopWDTimer();
			_superManager.VideoFrameFlow -= SuperManagerVideoFrameFlow;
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
		if (!flowState.HasValue || flowState.Value)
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
