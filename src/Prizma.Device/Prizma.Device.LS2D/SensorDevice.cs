using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class SensorDevice : IDisposable
{
	public const int ReadProfileDelay = 20;

	private readonly Device _device;

	private readonly CommonDevice _commonDevice;

	private readonly CameraDevice _cameraDevice;

	private readonly IStateUpdatable _stateUpdatable;

	private readonly ReadProfileFlowCmd _readProfileFlowCmd;

	private readonly double _binCodeCoeff;

	private readonly object _locker = new object();

	private Device _flowDevice;

	private ReadRetainedProfileCmd _readRetainedProfileCmd;

	private int _flowRecvBufferSize;

	private bool _profileFlowState;

	private bool _pendingProfileFlowChange;

	private bool _isClosed;

	public event InternalProfileFlowEventHandler ProfileFlow;

	public SensorDevice(CommonDevice commonDevice, CameraDevice cameraDevice, IStateUpdatable stateUpdatable, double binCodeCoeff)
	{
		if (commonDevice == null || cameraDevice == null || stateUpdatable == null)
		{
			throw new ArgumentNullException();
		}
		_commonDevice = commonDevice;
		_stateUpdatable = stateUpdatable;
		_device = commonDevice.GetDevice();
		_binCodeCoeff = binCodeCoeff;
		_cameraDevice = cameraDevice;
		_flowRecvBufferSize = -1;
		_readProfileFlowCmd = new ReadProfileFlowCmd(binCodeCoeff, cameraDevice.VideoFrameRegion, ProfileFlowAction, _device);
		cameraDevice.VideoFrameRegionChanged += CameraDeviceRegionChanged;
	}

	public Task<CommandResult> ReadRetainedProfile(Command virtualCommand = null)
	{
		RectangleInt retainedVideoFrameRegion = _cameraDevice.RetainedVideoFrameRegion;
		Command readRetainedProfileCmd;
		lock (_locker)
		{
			if (_readRetainedProfileCmd == null || _readRetainedProfileCmd.VideoFrameRegion != retainedVideoFrameRegion)
			{
				_readRetainedProfileCmd = new ReadRetainedProfileCmd(_binCodeCoeff, retainedVideoFrameRegion);
			}
			readRetainedProfileCmd = _readRetainedProfileCmd;
		}
		return _device.RunCommand(readRetainedProfileCmd, virtualCommand);
	}

	public Task<CommandResult> ReadProfile()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		if (_device.InjectVirtualCommand(ReadProfileCmd.Instance))
		{
			_cameraDevice.RetainMeasurement(ReadProfileCmd.Instance).ContinueWith(delegate(Task<CommandResult> t)
			{
				if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
				{
					Thread.Sleep(20);
					ReadProfile1(resultTcs);
				}
				else
				{
					_device.RemoveVirtualCommand(ReadProfileCmd.Instance);
					AsyncHelper.PropagateTaskStatus(t, resultTcs);
				}
			});
		}
		else
		{
			resultTcs.TrySetResult(CommandResult.CanceledResult);
		}
		return resultTcs.Task;
	}

	private void ReadProfile1(TaskCompletionSource<CommandResult> tcs)
	{
		ReadRetainedProfile(ReadProfileCmd.Instance).ContinueWith(delegate(Task<CommandResult> t)
		{
			_device.RemoveVirtualCommand(ReadProfileCmd.Instance);
			AsyncHelper.PropagateTaskStatus(t, tcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public Task<CommandResult> ReadIdentification()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		_commonDevice.ReadIdentification().ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				ReadIdentificationCmdResult readIdentificationCmdResult = (ReadIdentificationCmdResult)t.Result;
				if (readIdentificationCmdResult.TryParseSensorIdentification(out var result))
				{
					ReadIdentificationCmdResult result2 = new ReadIdentificationCmdResult(result, readIdentificationCmdResult.RawData, readIdentificationCmdResult.DataOffset, readIdentificationCmdResult.DataCount);
					resultTcs.TrySetResult(result2);
				}
				else
				{
					MessagesLS.Msg.TraceInformation(2210, _device.Identity, ReadIdentificationCmd.Instance.Identity);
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

	public Task<CommandResult> ReadSettings(SettingsType type)
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		_cameraDevice.ReadSettings(type).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				ReadSettingsCmdResult readSettingsCmdResult = (ReadSettingsCmdResult)t.Result;
				if (readSettingsCmdResult.TryParseSensorSettings(out var result))
				{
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

	public Task<CommandResult> SetLaserState(bool state)
	{
		SetLaserStateCmd instance = SetLaserStateCmd.GetInstance(state);
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> SetCalibrationState(bool state)
	{
		SetCalibrationStateCmd instance = SetCalibrationStateCmd.GetInstance(state);
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> SetProfileFlowOn(bool enableSignalStrength)
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed || _pendingProfileFlowChange)
			{
				TraceIncompatibleProfileFlow();
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			if (_flowDevice == null && !_commonDevice.TryCreateDevice(out _flowDevice, _flowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			if (!_profileFlowState && (!_device.InjectVirtualCommand(FakeReadProfileFlowCmd.Instance) || !_flowDevice.InjectVirtualCommand(_readProfileFlowCmd)))
			{
				_device.RemoveVirtualCommand(FakeReadProfileFlowCmd.Instance);
				_flowDevice.RemoveVirtualCommand(_readProfileFlowCmd);
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			_pendingProfileFlowChange = true;
			Command instance = SetProfileFlowStateCmd.GetInstance(state: true, enableSignalStrength);
			_flowDevice.RunCommand(instance).ContinueWith(delegate(Task<CommandResult> t)
			{
				lock (_locker)
				{
					if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
					{
						if (!_profileFlowState)
						{
							MessagesLS.Msg.TraceInformation(2224, _device.Identity);
						}
						_profileFlowState = true;
						_readProfileFlowCmd.SetOptions(enableSignalStrength);
						_readProfileFlowCmd.SetEnabled(value: true);
					}
					else if (!_profileFlowState)
					{
						_device.RemoveVirtualCommand(FakeReadProfileFlowCmd.Instance);
						_flowDevice.RemoveVirtualCommand(_readProfileFlowCmd);
					}
					_pendingProfileFlowChange = false;
				}
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		return resultTcs.Task;
	}

	private void CameraDeviceRegionChanged(object sender, EventArgs e)
	{
		_readProfileFlowCmd.SetVideoFrameRegion(_cameraDevice.VideoFrameRegion);
	}

	private void ProfileFlowAction(LS2DProfile profile)
	{
		this.ProfileFlow?.Invoke(profile);
	}

	private void TraceIncompatibleProfileFlow()
	{
		if (_pendingProfileFlowChange)
		{
			string identity = SetProfileFlowStateCmd.GetInstance(state: true).Identity;
			MessagesLS.Msg.TraceInformation(2203, _device.Identity, identity, identity);
		}
	}

	public Task<CommandResult> SetProfileFlowOff()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		lock (_locker)
		{
			if (_isClosed || _pendingProfileFlowChange)
			{
				TraceIncompatibleProfileFlow();
				resultTcs.TrySetResult(CommandResult.CanceledResult);
				return resultTcs.Task;
			}
			if (_flowDevice == null && !_commonDevice.TryCreateDevice(out _flowDevice, _flowRecvBufferSize, _device.CommandTimeout, _stateUpdatable, resultTcs))
			{
				return resultTcs.Task;
			}
			_readProfileFlowCmd.SetEnabled(value: false);
			_pendingProfileFlowChange = true;
			Command instance = SetProfileFlowStateCmd.GetInstance(state: false);
			_flowDevice.RunCommand(instance).ContinueWith(delegate(Task<CommandResult> t)
			{
				lock (_locker)
				{
					if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
					{
						if (_profileFlowState)
						{
							MessagesLS.Msg.TraceInformation(2225, _device.Identity);
						}
						_profileFlowState = false;
						_device.RemoveVirtualCommand(FakeReadProfileFlowCmd.Instance);
						_flowDevice.RemoveVirtualCommand(_readProfileFlowCmd);
					}
					_pendingProfileFlowChange = false;
				}
				AsyncHelper.PropagateTaskStatus(t, resultTcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		return resultTcs.Task;
	}

	public Task<CommandResult> ReadCalibrationTableBlock(int block)
	{
		ReadCalibrationTableBlockCmd command = new ReadCalibrationTableBlockCmd(block);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> ReadCalibrationTable(CancellationToken cToken)
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		if (_device.InjectVirtualCommand(ReadCalibrationTableCmd.Instance))
		{
			ReadCalibrationTable(cToken, taskCompletionSource);
		}
		else
		{
			taskCompletionSource.TrySetResult(CommandResult.CanceledResult);
		}
		return taskCompletionSource.Task;
	}

	private void ReadCalibrationTable(CancellationToken cToken, TaskCompletionSource<CommandResult> tcs)
	{
		CalibrationTableAccumulator accum = new CalibrationTableAccumulator(_binCodeCoeff);
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		ContinueReadingCalibrationTable(0, accum, cToken, taskCompletionSource);
		taskCompletionSource.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			_device.RemoveVirtualCommand(ReadCalibrationTableCmd.Instance);
			AsyncHelper.PropagateTaskStatus(t, tcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void ContinueReadingCalibrationTable(int block, CalibrationTableAccumulator accum, CancellationToken cToken, TaskCompletionSource<CommandResult> tcs)
	{
		bool flag;
		lock (_locker)
		{
			flag = _isClosed || cToken.IsCancellationRequested;
		}
		if (flag)
		{
			if (cToken.IsCancellationRequested)
			{
				MessagesLS.Msg.TraceInformation(2226, _device.Identity);
			}
			tcs.TrySetResult(CommandResult.CanceledResult);
			return;
		}
		if (block >= 32768)
		{
			MessagesLS.Msg.TraceInformation(2227, _device.Identity);
			tcs.TrySetResult(CommandResult.ErrorResult);
			return;
		}
		ReadCalibrationTableBlockCmd command = new ReadCalibrationTableBlockCmd(block);
		checked
		{
			_device.RunCommand(command, ReadCalibrationTableCmd.Instance).ContinueWith(delegate(Task<CommandResult> t)
			{
				if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
				{
					ReadCalibrationTableBlockCmdResult readCalibrationTableBlockCmdResult = (ReadCalibrationTableBlockCmdResult)t.Result;
					if (accum.Add(readCalibrationTableBlockCmdResult.Data, readCalibrationTableBlockCmdResult.Offset, readCalibrationTableBlockCmdResult.Count))
					{
						tcs.TrySetResult(new ReadCalibrationTableCmdResult(accum.CTable));
					}
					else
					{
						block++;
						if (unchecked(block % 32) >= 20)
						{
							block += 12;
						}
						ContinueReadingCalibrationTable(block, accum, cToken, tcs);
					}
				}
				else
				{
					AsyncHelper.PropagateTaskStatus(t, tcs);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
	}

	public Task<CommandResult> ReadSpecialBlock(int offset, int count)
	{
		ReadSpecialBlockCmd command = new ReadSpecialBlockCmd(offset, count);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> WriteSpecialBlock(byte[] data, int offset, int count, int blockOffset)
	{
		WriteSpecialBlockCmd command = new WriteSpecialBlockCmd(data, offset, count, blockOffset);
		return _device.RunCommand(command);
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

	public void Dispose()
	{
		lock (_locker)
		{
			if (!_isClosed)
			{
				_isClosed = true;
				_flowDevice?.Dispose();
				_cameraDevice.VideoFrameRegionChanged -= CameraDeviceRegionChanged;
			}
		}
	}
}
