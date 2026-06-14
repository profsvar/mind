using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class Sensor : ILS2D, IDisposable
{
	private readonly StateTracker _stateTracker;

	private readonly CommonDevice _commonDevice;

	private readonly CameraDevice _cameraDevice;

	private readonly SensorDevice _sensorDevice;

	private readonly TimeSyncDevice _timeSyncDevice;

	private readonly ThermostatDevice _thermostatDevice;

	private int _isClosed;

	public Type LS2DType => Type.Sensor;

	public SensorIdentification Identification { get; }

	public bool CurrentState => _stateTracker.State;

	public bool HasThermostat { get; }

	public event ProfileFlowEventHandler ProfileFlow;

	public event VideoFrameFlowEventHandler VideoFrameFlow;

	public event EventHandler StateChanged;

	internal Sensor(UdpConnector connector, SensorIdentification ident, SensorSettings settings, int commandTimeout, bool hasThermostat)
	{
		if (ident == null || settings == null)
		{
			throw new ArgumentNullException();
		}
		_stateTracker = new StateTracker(OnStateChanged);
		Device device = new Device(connector, _stateTracker, ident.Identity, commandTimeout);
		_commonDevice = new CommonDevice(device);
		_cameraDevice = new CameraDevice(_commonDevice, _stateTracker, settings.VideoFrameRegion);
		_sensorDevice = new SensorDevice(_commonDevice, _cameraDevice, _stateTracker, Utils.GetBinCodeCoeff(ident.Dot));
		_timeSyncDevice = new TimeSyncDevice(_commonDevice);
		Identification = ident;
		if (hasThermostat)
		{
			HasThermostat = true;
			_thermostatDevice = new ThermostatDevice(_commonDevice);
		}
		_sensorDevice.ProfileFlow += SensorDeviceProfileFlow;
		_cameraDevice.VideoFrameFlow += CameraDeviceVideoFrameFlow;
	}

	private void SensorDeviceProfileFlow(LS2DProfile profile)
	{
		this.ProfileFlow?.Invoke(this, new ProfileFlowEventArgs(profile));
	}

	private void CameraDeviceVideoFrameFlow(LS2DVideoFrame videoFrame)
	{
		this.VideoFrameFlow?.Invoke(this, new VideoFrameFlowEventArgs(videoFrame));
	}

	private void OnStateChanged()
	{
		this.StateChanged?.Invoke(this, EventArgs.Empty);
	}

	public Task<CommandResult> CopyRunningToFlash()
	{
		return _commonDevice.CopyRunningToFlash();
	}

	public Task<CommandResult> RetainMeasurement()
	{
		return _cameraDevice.RetainMeasurement();
	}

	public Task<CommandResult> SetExposure(ushort exposure)
	{
		return _cameraDevice.SetExposure(exposure);
	}

	public Task<CommandResult> SetSyncType(SyncType type)
	{
		return _cameraDevice.SetSyncType(type);
	}

	public Task<CommandResult> SetSmoothingsState(bool state)
	{
		return _cameraDevice.SetSmoothingState(state);
	}

	public Task<CommandResult> WriteVideoFrameRegion(RectangleInt region)
	{
		return _cameraDevice.WriteVideoFrameRegion(region);
	}

	public Task<CommandResult> ReadVideoFrame()
	{
		return _cameraDevice.ReadVideoFrame();
	}

	public Task<CommandResult> SetVideoFrameFlowOn()
	{
		return _cameraDevice.SetVideoFrameFlowOn();
	}

	public Task<CommandResult> SetVideoFrameFlowOff()
	{
		return _cameraDevice.SetVideoFrameFlowOff();
	}

	public Task<CommandResult> ReadIdentification()
	{
		return _sensorDevice.ReadIdentification();
	}

	public Task<CommandResult> ReadSettings(SettingsType type)
	{
		return _sensorDevice.ReadSettings(type);
	}

	public Task<CommandResult> SetLaserState(bool state)
	{
		return _sensorDevice.SetLaserState(state);
	}

	public Task<CommandResult> SetCalibrationState(bool state)
	{
		return _sensorDevice.SetCalibrationState(state);
	}

	public Task<CommandResult> ReadRetainedProfile()
	{
		return _sensorDevice.ReadRetainedProfile();
	}

	public Task<CommandResult> ReadProfile()
	{
		return _sensorDevice.ReadProfile();
	}

	public Task<CommandResult> SetProfileFlowOn(bool enableSignalStrength = false)
	{
		return _sensorDevice.SetProfileFlowOn(enableSignalStrength);
	}

	public Task<CommandResult> SetProfileFlowOff()
	{
		return _sensorDevice.SetProfileFlowOff();
	}

	public Task<CommandResult> ReadCalibrationTableBlock(int block)
	{
		return _sensorDevice.ReadCalibrationTableBlock(block);
	}

	public Task<CommandResult> ReadCalibrationTable(CancellationToken cToken)
	{
		return _sensorDevice.ReadCalibrationTable(cToken);
	}

	public Task<CommandResult> ReadSpecialBlock(int offset, int count)
	{
		return _sensorDevice.ReadSpecialBlock(offset, count);
	}

	public Task<CommandResult> WriteSpecialBlock(byte[] data, int offset, int count, int blockOffset)
	{
		return _sensorDevice.WriteSpecialBlock(data, offset, count, blockOffset);
	}

	public Task<CommandResult> ResetTimestamp()
	{
		return _timeSyncDevice.ResetTimestamp();
	}

	public Task<CommandResult> AdjustTimestamp(int correction)
	{
		return _timeSyncDevice.AdjustTimestamp(correction);
	}

	public Task<CommandResult> LearnTimeVariance(uint masterIPAddress)
	{
		return _timeSyncDevice.LearnTimeVariance(masterIPAddress);
	}

	public Task<CommandResult> SyncTimestamp(uint masterIPAddress, CancellationToken cToken, int count = 1)
	{
		return _timeSyncDevice.SyncTimestamp(masterIPAddress, cToken, count);
	}

	public Task<CommandResult> ReadTemperature()
	{
		if (!HasThermostat)
		{
			throw new InvalidOperationException();
		}
		return _thermostatDevice.ReadTemperature();
	}

	public void SetDefaultRecvBufferSize(int size)
	{
		_commonDevice.SetFlowRecvBufferSize(size);
	}

	public void SetFlowRecvBufferSize(int size)
	{
		_sensorDevice.SetFlowRecvBufferSize(size);
	}

	public void SetVideoRecvBufferSize(int size)
	{
		_cameraDevice.SetVideoRecvBufferSize(size);
	}

	public void SetVideoFlowRecvBufferSize(int size)
	{
		_cameraDevice.SetVideoFlowRecvBufferSize(size);
	}

	public void Dispose()
	{
		if (Interlocked.CompareExchange(ref _isClosed, 1, 0) == 0)
		{
			MessagesLS.Msg.TraceInformation(2235, _commonDevice.Identity);
			_sensorDevice.ProfileFlow -= SensorDeviceProfileFlow;
			_cameraDevice.VideoFrameFlow -= CameraDeviceVideoFrameFlow;
			_cameraDevice.Dispose();
			_sensorDevice.Dispose();
			_timeSyncDevice.Dispose();
			_commonDevice.GetDevice().Dispose();
		}
	}
}
