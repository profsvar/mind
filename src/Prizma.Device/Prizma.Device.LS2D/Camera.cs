using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class Camera : ILS2D, IDisposable
{
	public const int VideoWidth = 1280;

	public const int VideoHeight = 1024;

	private readonly StateTracker _stateTracker;

	private readonly CommonDevice _commonDevice;

	private readonly CameraDevice _cameraDevice;

	private int _isClosed;

	public Type LS2DType => Type.Camera;

	public Identification Identification { get; }

	public bool CurrentState => _stateTracker.State;

	public event VideoFrameFlowEventHandler VideoFrameFlow;

	public event EventHandler StateChanged;

	internal Camera(UdpConnector connector, Identification ident, CameraSettings settings, int commandTimeout)
	{
		if (ident == null || settings == null)
		{
			throw new ArgumentNullException();
		}
		_stateTracker = new StateTracker(OnStateChanged);
		Device device = new Device(connector, _stateTracker, ident.Identity, commandTimeout);
		_commonDevice = new CommonDevice(device);
		_cameraDevice = new CameraDevice(_commonDevice, _stateTracker, settings.VideoFrameRegion);
		Identification = ident;
		_cameraDevice.VideoFrameFlow += CameraDeviceVideoFrameFlow;
	}

	private void CameraDeviceVideoFrameFlow(LS2DVideoFrame videoFrame)
	{
		this.VideoFrameFlow?.Invoke(this, new VideoFrameFlowEventArgs(videoFrame));
	}

	private void OnStateChanged()
	{
		this.StateChanged?.Invoke(this, EventArgs.Empty);
	}

	public Task<CommandResult> ReadIdentification()
	{
		return _commonDevice.ReadIdentification();
	}

	public Task<CommandResult> CopyRunningToFlash()
	{
		return _commonDevice.CopyRunningToFlash();
	}

	public Task<CommandResult> ReadSettings(SettingsType type)
	{
		return _cameraDevice.ReadSettings(type);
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

	public void SetDefaultRecvBufferSize(int size)
	{
		_commonDevice.SetFlowRecvBufferSize(size);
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
			_cameraDevice.VideoFrameFlow -= CameraDeviceVideoFrameFlow;
			_cameraDevice.Dispose();
			_commonDevice.GetDevice().Dispose();
		}
	}
}
