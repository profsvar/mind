using System;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class VideoFrameRegionParamController : ISensorParamControllable, IDisposable
{
	private readonly SensorParamController2 _controller;

	private readonly SuperManager _superManager;

	private readonly CameraParam _cameraParam;

	public SensorParamType Type => SensorParamType.VideoFrameRegion;

	public VideoFrameRegionParamController(SuperManager superManager, SensorParamController2 controller)
	{
		if (superManager == null || controller == null)
		{
			throw new ArgumentNullException();
		}
		_superManager = superManager;
		_controller = controller;
		_cameraParam = Sys.Instance.ParamSource.Camera;
		controller.Update(Type, _cameraParam.Region, SetParam);
		_cameraParam.ParamChanged += ParamChanged;
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 8)
		{
			_controller.Update(Type, _cameraParam.Region);
		}
	}

	public Task TakeControl()
	{
		return _controller.Enable(Type);
	}

	public Task TakeControlWithSingleParam(object param)
	{
		return _controller.EnableWithSingleParam(Type, param);
	}

	public Task ReleaseControl()
	{
		return _controller.Disable(Type);
	}

	private Task<CommandResult> SetParam(object param)
	{
		RectangleInt videoFrameRegion = (RectangleInt)param;
		return _superManager.SetVideoFrameRegion(videoFrameRegion);
	}

	public void Dispose()
	{
		_cameraParam.ParamChanged -= ParamChanged;
	}
}
