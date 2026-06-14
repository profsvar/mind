using System;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class LaserStateParamController : ISensorParamControllable, IDisposable
{
	private readonly SensorParamController2 _controller;

	private readonly SuperManager _superManager;

	private readonly ShMem _shMem;

	public SensorParamType Type => SensorParamType.LaserState;

	public LaserStateParamController(SuperManager superManager, SensorParamController2 controller)
	{
		if (superManager == null || controller == null)
		{
			throw new ArgumentNullException();
		}
		_superManager = superManager;
		_controller = controller;
		_shMem = Sys.Instance.ShMem;
		controller.Update(Type, _shMem.SensorLaserState, SetParam);
		_shMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 2)
		{
			_controller.Update(Type, _shMem.SensorLaserState);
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

	private Task<CommandResult> SetParam(object state)
	{
		return _superManager.SetLaserState((bool)state);
	}

	public void Dispose()
	{
		_shMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
	}
}
