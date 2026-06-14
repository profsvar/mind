using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class ExposureParamController : ISensorParamControllable, IDisposable
{
	private readonly SensorParamController2 _controller;

	private readonly SuperManager _superManager;

	private readonly AutomaticExposureManager _automaticExposureManager;

	private readonly GeneralParam _generalParam;

	private readonly ShMem _shMem;

	private int _updateCounter;

	public SensorParamType Type => SensorParamType.Exposure;

	public ExposureParamController(SuperManager superManager, SensorParamController2 controller)
	{
		if (superManager == null || controller == null)
		{
			throw new ArgumentNullException();
		}
		Sys instance = Sys.Instance;
		_superManager = superManager;
		_controller = controller;
		_generalParam = instance.ParamSource.General;
		_shMem = instance.ShMem;
		_automaticExposureManager = new AutomaticExposureManager(superManager, instance.CurrentSettings.SensorConfig.AutomaticExposureConfig);
		bool isAutomatic;
		int? exposure = GetExposure(out isAutomatic);
		_controller.Update(Type, exposure, SetParam);
		_automaticExposureManager.IsEnabled = isAutomatic;
		_generalParam.ParamChanged += ParamChanged;
		_shMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
	}

	private int? GetExposure(out bool isAutomatic)
	{
		return _generalParam.GetManagedExposure(out isAutomatic) ?? Sys.Instance.ShMem.DefaultSensorSettings?.Exposure;
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		int key = e.Key;
		if ((uint)(key - 1) <= 1u || key == 4)
		{
			UpdateExposure();
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 1)
		{
			UpdateExposure();
			_shMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		}
	}

	private void UpdateExposure()
	{
		int num = Interlocked.Increment(ref _updateCounter);
		if (num == 1)
		{
			do
			{
				bool isAutomatic;
				int? exposure = GetExposure(out isAutomatic);
				_controller.Update(Type, exposure);
				_automaticExposureManager.IsEnabled = isAutomatic;
				num = Interlocked.Decrement(ref _updateCounter);
			}
			while (num > 0);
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

	private Task<CommandResult> SetParam(object exposure)
	{
		int? num = (int?)exposure;
		if (!num.HasValue)
		{
			return Task.FromResult(CommandResult.SucceededResult);
		}
		return _superManager.SetExposure(checked((ushort)num.Value));
	}

	public void Dispose()
	{
		_generalParam.ParamChanged -= ParamChanged;
		_shMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_automaticExposureManager.Dispose();
	}
}
