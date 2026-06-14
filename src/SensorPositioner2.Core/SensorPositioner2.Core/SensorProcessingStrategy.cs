using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Device.LS2D;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class SensorProcessingStrategy
{
	private sealed class ProcessingData
	{
		public bool IsValid { get; set; }

		public LS2DProfile Profile { get; private set; }

		public IExternalSystemState ExternalSystemState { get; private set; }

		public TimeSpan LocalTimestamp { get; private set; }

		public ProcessingData()
		{
		}

		public ProcessingData(ProcessingData otherInstance)
		{
			IsValid = otherInstance.IsValid;
			Profile = otherInstance.Profile;
			ExternalSystemState = otherInstance.ExternalSystemState;
			LocalTimestamp = otherInstance.LocalTimestamp;
		}

		public void Update(LS2DProfile profile, IExternalSystemState externalSystemState, TimeSpan localTimestamp)
		{
			Profile = profile;
			ExternalSystemState = externalSystemState;
			LocalTimestamp = localTimestamp;
		}
	}

	private const long FpsInterval = 10000000L;

	private readonly SensorProcessingManager _processingManager;

	private readonly ExternalSystemContext _externalSystemContext;

	private readonly ActionManager _actionManager;

	private readonly ProcessingStateManager _processingStateManager;

	private readonly object _locker = new object();

	private readonly ProcessingData _nextProcessingData;

	private Task _processingTask;

	private int _fpsProfiles;

	private int _fpsHandledProfiles;

	private long _fpsTicks;

	public SensorProcessingStrategy(SensorRange range, MultiPassWeldingType mpwType, ActionManager actionManager, ExternalSystemContext externalSystemContext, CoordinateConverterManager coordinateConverterManager, ProcessingStateManager processingStateManager)
	{
		if (range == null || actionManager == null || externalSystemContext == null || processingStateManager == null)
		{
			throw new ArgumentNullException();
		}
		_externalSystemContext = externalSystemContext;
		_actionManager = actionManager;
		_processingStateManager = processingStateManager;
		ProcessingManager manager = new ProcessingManager(range.Distance, range.FarWidth);
		IMultiPassWeldingProcessable processor = MultiPassWeldingManager.GetProcessor(mpwType);
		_processingManager = new SensorProcessingManager(manager, coordinateConverterManager, processor);
		_nextProcessingData = new ProcessingData();
	}

	public void Process(LS2DProfile profile, int? sensorTimestamp, TimeSpan localTimestamp)
	{
		CountStats(localTimestamp.Ticks);
		if (profile.IsCalibrated != true)
		{
			return;
		}
		_externalSystemContext.Link(sensorTimestamp, localTimestamp).ContinueWith(delegate(Task<IExternalSystemState> t)
		{
			if (t.Status == TaskStatus.RanToCompletion)
			{
				TaskCompletionSource<bool> taskCompletionSource;
				lock (_locker)
				{
					if (_processingTask != null)
					{
						_nextProcessingData.Update(profile, t.Result, localTimestamp);
						_nextProcessingData.IsValid = true;
						return;
					}
					taskCompletionSource = new TaskCompletionSource<bool>();
					_processingTask = taskCompletionSource.Task;
				}
				HandleProfile(profile, t.Result, localTimestamp, taskCompletionSource);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void HandleProfile(LS2DProfile profile, IExternalSystemState externalSystemState, TimeSpan localTimestamp, TaskCompletionSource<bool> tcs)
	{
		Task.Run(delegate
		{
			ParamSource paramSource = Sys.Instance.ParamSource.TakeSnapshot();
			ProcessingState state = _processingStateManager.GetState(paramSource, localTimestamp);
			Result result = _processingManager.DoProcess(profile, paramSource, externalSystemState, state);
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
				if (_nextProcessingData.IsValid)
				{
					processingData = new ProcessingData(_nextProcessingData);
					taskCompletionSource = new TaskCompletionSource<bool>();
					_processingTask = taskCompletionSource.Task;
					_nextProcessingData.IsValid = false;
				}
				else
				{
					_processingTask = null;
				}
			}
			Interlocked.Increment(ref _fpsHandledProfiles);
			if (processingData != null)
			{
				HandleProfile(processingData.Profile, processingData.ExternalSystemState, processingData.LocalTimestamp, taskCompletionSource);
			}
			tcs.TrySetResult(t.Status == TaskStatus.RanToCompletion);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public Task FinishPendingProcesses()
	{
		_externalSystemContext.CancelPendingLinkRequests();
		Task processingTask;
		lock (_locker)
		{
			_nextProcessingData.IsValid = false;
			processingTask = _processingTask;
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
