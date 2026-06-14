using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class CameraDevice : IDisposable
{
	private class DelayTimerParam
	{
		public int Retries { get; set; }

		public TaskCompletionSource<CommandResult> Tcs { get; set; }
	}

	public const int VideoWidth = 1280;

	public const int VideoHeight = 1024;

	public const int ReadVideoTimeout = 500;

	public const int VideoFlowStopInterval = 50;

	public const int VideoFlowStopRetries = 5;

	private readonly Device _device;

	private readonly CommonDevice _commonDevice;

	private readonly IStateUpdatable _stateUpdatable;

	private readonly ReadVideoFrameFlowCmd _readVideoFrameFlowCmd;

	private readonly object _locker = new object();

	private Device _videoDevice;

	private Device _videoFlowDevice;

	private Timer _videoFlowDelayTimer;

	private bool _videoFlowState;

	private bool _pendingVideoFlowChange;

	private RectangleInt _videoFrameRegion;

	private RectangleInt _retainedVideoFrameRegion;

	private int _videoRecvBufferSize;

	private int _videoFlowRecvBufferSize;

	private bool _isClosed;

	public RectangleInt VideoFrameRegion
	{
		get
		{
			lock (_locker)
			{
				return _videoFrameRegion;
			}
		}
	}

	public RectangleInt RetainedVideoFrameRegion
	{
		get
		{
			lock (_locker)
			{
				return _retainedVideoFrameRegion;
			}
		}
	}

	public event EventHandler VideoFrameRegionChanged;

	public event InternalVideoFrameFlowEventHandler VideoFrameFlow;

	public CameraDevice(CommonDevice commonDevice, IStateUpdatable stateUpdatable, RectangleInt videoFrameRegion)
	{
		if (commonDevice == null || stateUpdatable == null)
		{
			throw new ArgumentNullException();
		}
		_commonDevice = commonDevice;
		_stateUpdatable = stateUpdatable;
		_device = commonDevice.GetDevice();
		_videoFrameRegion = videoFrameRegion;
		_retainedVideoFrameRegion = videoFrameRegion;
		_videoRecvBufferSize = 1966080;
		_videoFlowRecvBufferSize = 3276800;
		_readVideoFrameFlowCmd = new ReadVideoFrameFlowCmd(videoFrameRegion, VideoFrameFlowAction, _device);
	}

	public Task<CommandResult> RetainMeasurement(Command virtualCommand = null)
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		RectangleInt videoFrameRegion = VideoFrameRegion;
		_device.RunCommand(RetainMeasurementCmd.Instance, virtualCommand).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				lock (_locker)
				{
					_retainedVideoFrameRegion = videoFrameRegion;
				}
			}
			AsyncHelper.PropagateTaskStatus(t, resultTcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
		return resultTcs.Task;
	}

	public Task<CommandResult> ReadSettings(SettingsType type)
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		_commonDevice.ReadSettings(type).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				ReadSettingsCmdResult readSettingsCmdResult = (ReadSettingsCmdResult)t.Result;
				if (readSettingsCmdResult.TryParseCameraSettings(out var result))
				{
					if (SetVideoFrameRegion(result.VideoFrameRegion))
					{
						this.VideoFrameRegionChanged?.Invoke(this, EventArgs.Empty);
					}
					ReadSettingsCmdResult result2 = new ReadSettingsCmdResult(result, readSettingsCmdResult.RawData, readSettingsCmdResult.DataOffset, readSettingsCmdResult.DataCount);
					resultTcs.TrySetResult(result2);
				}
				else
				{
					MessagesLS.Msg.TraceInformation(2210, _device.Identity, ReadSettingsCmd.GetInstance(type).Identity);
					resultTcs.TrySetResult(CommandResult.ErrorResult);
				}
			}
			else
			{
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		return resultTcs.Task;
	}

	public Task<CommandResult> SetExposure(ushort exposure)
	{
		SetExposureCmd command = new SetExposureCmd(exposure);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> SetSyncType(SyncType type)
	{
		SetSyncTypeCmd instance = SetSyncTypeCmd.GetInstance(type);
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> SetSmoothingState(bool state)
	{
		SetSmoothingStateCmd instance = SetSmoothingStateCmd.GetInstance(state);
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> WriteVideoFrameRegion(RectangleInt region)
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		WriteVideoFrameRegionCmd command = new WriteVideoFrameRegionCmd(region);
		_device.RunCommand(command).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded && SetVideoFrameRegion(region))
			{
				this.VideoFrameRegionChanged?.Invoke(this, EventArgs.Empty);
			}
			AsyncHelper.PropagateTaskStatus(t, resultTcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
		return resultTcs.Task;
	}

	public Task<CommandResult> ReadVideoFrame()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		Device videoDevice;
		lock (_locker)
		{
			if (_isClosed)
			{
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			if (_videoDevice == null && !_commonDevice.TryCreateDevice(out _videoDevice, _videoRecvBufferSize, 500, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			videoDevice = _videoDevice;
		}
		if (_device.InjectVirtualCommand(FakeReadVideoFrameCmd.Instance))
		{
			ReadVideoFrameCmd command = new ReadVideoFrameCmd(VideoFrameRegion, _device);
			videoDevice.RunCommand(command).ContinueWith(delegate(Task<CommandResult> t)
			{
				_device.RemoveVirtualCommand(FakeReadVideoFrameCmd.Instance);
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			resultTcs.TrySetResult(CommandResult.CanceledResult);
		}
		return resultTcs.Task;
	}

	public Task<CommandResult> SetVideoFrameFlowOn()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed || _pendingVideoFlowChange)
			{
				TraceIncompatibleVideoFrameFlow();
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			if (_videoFlowDevice == null && !_commonDevice.TryCreateDevice(out _videoFlowDevice, _videoFlowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			if (!_videoFlowState && (!_device.InjectVirtualCommand(FakeReadVideoFrameFlowCmd.Instance) || !_videoFlowDevice.InjectVirtualCommand(_readVideoFrameFlowCmd)))
			{
				_device.RemoveVirtualCommand(FakeReadVideoFrameFlowCmd.Instance);
				_videoFlowDevice.RemoveVirtualCommand(_readVideoFrameFlowCmd);
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			_pendingVideoFlowChange = true;
			_videoFlowDevice.RunCommand(SetVideoFrameFlowStateCmd.InstanceEnable).ContinueWith(delegate(Task<CommandResult> t)
			{
				lock (_locker)
				{
					if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
					{
						if (!_videoFlowState)
						{
							MessagesLS.Msg.TraceInformation(2229, _device.Identity);
						}
						_videoFlowState = true;
						_readVideoFrameFlowCmd.SetEnabled(value: true);
					}
					else if (!_videoFlowState)
					{
						_device.RemoveVirtualCommand(FakeReadVideoFrameFlowCmd.Instance);
						_videoFlowDevice.RemoveVirtualCommand(_readVideoFrameFlowCmd);
					}
					_pendingVideoFlowChange = false;
				}
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		return resultTcs.Task;
	}

	private void VideoFrameFlowAction(LS2DVideoFrame videoFrame)
	{
		this.VideoFrameFlow?.Invoke(videoFrame);
	}

	private void TraceIncompatibleVideoFrameFlow()
	{
		if (_pendingVideoFlowChange)
		{
			string identity = SetVideoFrameFlowStateCmd.InstanceEnable.Identity;
			MessagesLS.Msg.TraceInformation(2203, _device.Identity, identity, identity);
		}
	}

	public Task<CommandResult> SetVideoFrameFlowOff()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed || _pendingVideoFlowChange)
			{
				TraceIncompatibleVideoFrameFlow();
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			if (_videoFlowDevice == null && !_commonDevice.TryCreateDevice(out _videoFlowDevice, _videoFlowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			_readVideoFrameFlowCmd.SetEnabled(value: false);
			_readVideoFrameFlowCmd.RestartTimer();
			_pendingVideoFlowChange = true;
			_videoFlowDevice.RunCommand(SetVideoFrameFlowStateCmd.InstanceDisable).ContinueWith(delegate(Task<CommandResult> t)
			{
				bool flag = false;
				lock (_locker)
				{
					if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
					{
						if (!_isClosed)
						{
							DelayTimerParam state = new DelayTimerParam
							{
								Tcs = resultTcs
							};
							_videoFlowDelayTimer = new Timer(DelayTimerElapsed, state, 50, -1);
							return;
						}
						flag = true;
					}
					_pendingVideoFlowChange = false;
				}
				if (flag)
				{
					resultTcs.TrySetResult(CommandResult.ErrorResult);
				}
				else
				{
					AsyncHelper.PropagateTaskStatus(t, resultTcs);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		return resultTcs.Task;
	}

	private void DelayTimerElapsed(object state)
	{
		DelayTimerParam delayTimerParam = (DelayTimerParam)state;
		bool flag = false;
		checked
		{
			lock (_locker)
			{
				if (_readVideoFrameFlowCmd.TimeSinceLastPart < 50)
				{
					if (!_isClosed)
					{
						if (delayTimerParam.Retries < 5)
						{
							delayTimerParam.Retries++;
							_videoFlowDelayTimer.Change(50, -1);
							return;
						}
						MessagesLS.Msg.TraceInformation(2231, _device.Identity);
					}
				}
				else
				{
					if (_videoFlowState)
					{
						MessagesLS.Msg.TraceInformation(2230, _device.Identity);
					}
					_videoFlowState = false;
					_device.RemoveVirtualCommand(FakeReadVideoFrameFlowCmd.Instance);
					_videoFlowDevice.RemoveVirtualCommand(_readVideoFrameFlowCmd);
					flag = true;
				}
				_pendingVideoFlowChange = false;
				_videoFlowDelayTimer.Dispose();
				_videoFlowDelayTimer = null;
			}
			delayTimerParam.Tcs.TrySetResult(flag ? CommandResult.SucceededResult : CommandResult.ErrorResult);
		}
	}

	private bool SetVideoFrameRegion(RectangleInt val)
	{
		lock (_locker)
		{
			if (_videoFrameRegion == val)
			{
				return false;
			}
			_videoFrameRegion = val;
			_readVideoFrameFlowCmd.SetVideoFrameRegion(val);
			return true;
		}
	}

	public void SetVideoRecvBufferSize(int size)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			_videoRecvBufferSize = size;
			_videoDevice?.SetRecvBufferSize(size);
		}
	}

	public void SetVideoFlowRecvBufferSize(int size)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			_videoFlowRecvBufferSize = size;
			_videoFlowDevice?.SetRecvBufferSize(size);
		}
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (!_isClosed)
			{
				_isClosed = true;
				_videoDevice?.Dispose();
				_videoFlowDevice?.Dispose();
			}
		}
	}
}
