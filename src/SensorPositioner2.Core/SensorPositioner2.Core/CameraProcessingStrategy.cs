using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class CameraProcessingStrategy
{
	private sealed class ProcessingData
	{
		public LS2DVideoFrame VideoFrame { get; }

		public IExternalSystemState ExternalSystemState { get; }

		public TimeSpan LocalTimestamp { get; }

		public ProcessingData(LS2DVideoFrame videoFrame, IExternalSystemState externalSystemState, TimeSpan localTimestamp)
		{
			VideoFrame = videoFrame;
			ExternalSystemState = externalSystemState;
			LocalTimestamp = localTimestamp;
		}
	}

	private const long FpsInterval = 10000000L;

	private readonly CameraProcessingManager _processingManager;

	private readonly ExternalSystemContext _externalSystemContext;

	private readonly ActionManager _actionManager;

	private readonly ProcessingStateManager _processingStateManager;

	private readonly object _locker = new object();

	private Task _processingTask;

	private ProcessingData _nextProcessingData;

	private int _fpsProfiles;

	private int _fpsHandledProfiles;

	private long _fpsTicks;

	public CameraProcessingStrategy(SensorRange range, double pixelSize, ActionManager actionManager, ExternalSystemContext externalSystemContext, CoordinateConverterManager coordinateConverterManager, ProcessingStateManager processingStateManager)
	{
		if (range == null || actionManager == null || externalSystemContext == null || processingStateManager == null)
		{
			throw new ArgumentNullException();
		}
		_externalSystemContext = externalSystemContext;
		_actionManager = actionManager;
		_processingStateManager = processingStateManager;
		ProcessingManager manager = new ProcessingManager(range.Distance, range.FarWidth);
		_processingManager = new CameraProcessingManager(manager, coordinateConverterManager, pixelSize);
	}

	public void Process(LS2DVideoFrame videoFrame, TimeSpan localTimestamp)
	{
		CountStats(localTimestamp.Ticks);
		Task<IExternalSystemState> task = _externalSystemContext.Link(null, localTimestamp);
		TaskCompletionSource<bool> tcs;
		if (task.IsCompleted)
		{
			if (task.Status != TaskStatus.RanToCompletion)
			{
				return;
			}
			lock (_locker)
			{
				if (_processingTask != null)
				{
					if (_nextProcessingData == null || !(localTimestamp <= _nextProcessingData.LocalTimestamp))
					{
						_nextProcessingData = new ProcessingData(videoFrame, task.Result, localTimestamp);
					}
					return;
				}
				tcs = new TaskCompletionSource<bool>();
				_processingTask = tcs.Task;
			}
			HandleVideoFrame(videoFrame, task.Result, localTimestamp, tcs);
			return;
		}
		task.ContinueWith(delegate(Task<IExternalSystemState> t)
		{
			lock (_locker)
			{
				if (t.Status != TaskStatus.RanToCompletion)
				{
					return;
				}
				if (_processingTask != null)
				{
					if (_nextProcessingData == null || !(localTimestamp <= _nextProcessingData.LocalTimestamp))
					{
						_nextProcessingData = new ProcessingData(videoFrame, task.Result, localTimestamp);
					}
					return;
				}
				tcs = new TaskCompletionSource<bool>();
				_processingTask = tcs.Task;
			}
			HandleVideoFrame(videoFrame, t.Result, localTimestamp, tcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void HandleVideoFrame(LS2DVideoFrame videoFrame, IExternalSystemState externalSystemState, TimeSpan localTimestamp, TaskCompletionSource<bool> tcs)
	{
		Task.Run(delegate
		{
			ParamSource paramSource = Sys.Instance.ParamSource.TakeSnapshot();
			ProcessingState state = _processingStateManager.GetState(paramSource, localTimestamp);
			Result result = _processingManager.DoProcess(videoFrame, paramSource, externalSystemState, state);
			if (result != null)
			{
				_actionManager.DoActions(result);
				Sys.Instance.ShMem.SetCurrentResult(result);
			}
		}).ContinueWith(delegate(Task t)
		{
			ProcessingData processingData = null;
			TaskCompletionSource<bool> taskCompletionSource = null;
			lock (_locker)
			{
				if (_nextProcessingData != null)
				{
					processingData = _nextProcessingData;
					_nextProcessingData = null;
					taskCompletionSource = new TaskCompletionSource<bool>();
					_processingTask = taskCompletionSource.Task;
				}
				else
				{
					_processingTask = null;
				}
			}
			Interlocked.Increment(ref _fpsHandledProfiles);
			tcs.TrySetResult(t.Status == TaskStatus.RanToCompletion);
			if (processingData != null)
			{
				HandleVideoFrame(processingData.VideoFrame, processingData.ExternalSystemState, processingData.LocalTimestamp, taskCompletionSource);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public Task FinishPendingProcesses()
	{
		_externalSystemContext.CancelPendingLinkRequests();
		Task processingTask;
		lock (_locker)
		{
			processingTask = _processingTask;
			_nextProcessingData = null;
		}
		return processingTask ?? Task.CompletedTask;
	}

	private void CountStats(long ticks)
	{
		if (checked(ticks - Interlocked.Read(ref _fpsTicks)) >= 10000000)
		{
			Interlocked.Exchange(ref _fpsTicks, ticks);
			Interlocked.Exchange(ref _fpsHandledProfiles, 0);
			Interlocked.Exchange(ref _fpsProfiles, 0);
		}
		Interlocked.Increment(ref _fpsProfiles);
	}
}
