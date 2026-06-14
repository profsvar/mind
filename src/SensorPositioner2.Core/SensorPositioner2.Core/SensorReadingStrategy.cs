using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class SensorReadingStrategy : SequentialReadingStrategy
{
	private readonly SensorParamManager _sensorParamManager;

	private readonly SensorProcessingStrategy _processingStrategy;

	public override StrategyType StrategyType => StrategyType.Sensor;

	public SensorReadingStrategy(SuperManager superManager, int readInterval, SensorParamManager sensorParamManager, SensorProcessingStrategy processingStrategy)
		: base(superManager, readInterval)
	{
		if (sensorParamManager == null || processingStrategy == null)
		{
			throw new ArgumentNullException();
		}
		_sensorParamManager = sensorParamManager;
		_processingStrategy = processingStrategy;
	}

	public override Task<bool> Read()
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		_superManager.ReadProfile().ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				TimeSpan timestamp = Sys.Instance.LocalSystemContext.Timestamp;
				LS2DProfile profile = ((ReadProfileCmdResult)t.Result).Profile;
				Read1(profile, timestamp, tcs);
			}
			else
			{
				tcs.TrySetResult(result: false);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		return tcs.Task;
	}

	private void Read1(LS2DProfile profile, TimeSpan timestamp, TaskCompletionSource<bool> tcs)
	{
		_processingStrategy.Process(profile, null, timestamp);
		_processingStrategy.FinishPendingProcesses().ContinueWith(delegate(Task t, object s)
		{
			((TaskCompletionSource<bool>)s).TrySetResult(result: true);
		}, tcs, TaskContinuationOptions.ExecuteSynchronously);
	}

	public override Task Load(CancellationToken cToken)
	{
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
}
