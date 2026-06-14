using System;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class SmoothingParamController : ISensorParamControllable, IDisposable
{
	private readonly SensorParamController2 _controller;

	private readonly SuperManager _superManager;

	public SensorParamType Type => SensorParamType.Smoothing;

	public SmoothingParamController(SuperManager superManager, SensorParamController2 controller)
	{
		if (superManager == null || controller == null)
		{
			throw new ArgumentNullException();
		}
		_superManager = superManager;
		_controller = controller;
		controller.Update(Type, true, SetParam);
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

	private Task<CommandResult> SetParam(object state)
	{
		return _superManager.SetSmoothing((bool)state);
	}

	public void Dispose()
	{
	}
}
