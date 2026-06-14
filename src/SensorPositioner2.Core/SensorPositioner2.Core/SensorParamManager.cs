using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal class SensorParamManager : IDisposable
{
	private readonly SensorParamController2 _sensorParamController;

	private readonly Dictionary<SensorParamType, ISensorParamControllable> _paramControllables;

	public SensorParamManager(SuperManager superManager)
	{
		_sensorParamController = new SensorParamController2();
		_paramControllables = new Dictionary<SensorParamType, ISensorParamControllable>
		{
			{
				SensorParamType.VideoFrameRegion,
				new VideoFrameRegionParamController(superManager, _sensorParamController)
			},
			{
				SensorParamType.LaserState,
				new LaserStateParamController(superManager, _sensorParamController)
			},
			{
				SensorParamType.Exposure,
				new ExposureParamController(superManager, _sensorParamController)
			},
			{
				SensorParamType.Smoothing,
				new SmoothingParamController(superManager, _sensorParamController)
			}
		};
	}

	public Task TakeControl(SensorParamType type)
	{
		if (_paramControllables.TryGetValue(type, out var value))
		{
			return value.TakeControl();
		}
		throw new ArgumentOutOfRangeException();
	}

	public Task TakeControlWithSingleParam(SensorParamType type, object param)
	{
		if (_paramControllables.TryGetValue(type, out var value))
		{
			return value.TakeControlWithSingleParam(param);
		}
		throw new ArgumentOutOfRangeException();
	}

	public Task ReleaseControl(SensorParamType type)
	{
		if (_paramControllables.TryGetValue(type, out var value))
		{
			return value.ReleaseControl();
		}
		throw new ArgumentOutOfRangeException();
	}

	public void Dispose()
	{
		foreach (ISensorParamControllable value in _paramControllables.Values)
		{
			value.Dispose();
		}
		_sensorParamController.Dispose();
	}
}
