using System;
using System.Collections.Generic;
using System.Threading;
using Prizma.Device.LS2D;
using Prizma.MathTools;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal sealed class AutomaticExposureManager : IDisposable
{
	private readonly SuperManager _superManager;

	private readonly GeneralParam _generalParam;

	private readonly AutomaticExposureConfig _config;

	private readonly double _stepCoeff;

	private int _isEnabled;

	public bool IsEnabled
	{
		get
		{
			return Interlocked.CompareExchange(ref _isEnabled, 0, 0) == 1;
		}
		set
		{
			int num = (value ? 1 : 0);
			if (Interlocked.Exchange(ref _isEnabled, num) != num)
			{
				_superManager.SetProfileFlowOptions(value);
			}
		}
	}

	public AutomaticExposureManager(SuperManager superManager, AutomaticExposureConfig config)
	{
		if (superManager == null || config == null)
		{
			throw new ArgumentNullException();
		}
		_superManager = superManager;
		_config = config;
		_generalParam = Sys.Instance.ParamSource.General;
		_stepCoeff = 1.0 + (double)_config.Step * 0.01;
		_superManager.ProfileFlow += SuperManagerProfileFlow;
	}

	private void SuperManagerProfileFlow(object sender, ProfileFlowEventArgs args)
	{
		LS2DProfile profile = args.Profile;
		if (profile.SignalStrength == null || !profile.ExtendedHeader.IsValid || !IsEnabled)
		{
			return;
		}
		int exposure = _generalParam.Exposure;
		if (profile.ExtendedHeader.Exposure != exposure)
		{
			return;
		}
		int num = CheckSignalStrength(profile.SignalStrength);
		checked
		{
			if (num < 0)
			{
				exposure = (int)((double)exposure * _stepCoeff);
			}
			else
			{
				if (num <= 0)
				{
					return;
				}
				exposure = (int)((double)exposure / _stepCoeff);
			}
			_generalParam.Exposure = Utils.Clamp(exposure, _config.MinExposure, _config.MaxExposure);
		}
	}

	private int CheckSignalStrength(List<byte> signalStrength)
	{
		if (signalStrength.Count < 10)
		{
			return 0;
		}
		List<double> list = signalStrength.ConvertAll((Converter<byte, double>)((byte t) => (int)t));
		double param = WeightedAvg.CalculateWelschCoeff(list, 0.5, 0.8);
		if (WeightedAvg.Calculate(list, DistanceType.WELSCH, param, 1E-05, out var avg))
		{
			if (!(avg > (double)(int)_config.HighLimit))
			{
				if (!(avg < (double)(int)_config.LowLimit))
				{
					return 0;
				}
				return -1;
			}
			return 1;
		}
		return 0;
	}

	public void Dispose()
	{
		_superManager.ProfileFlow -= SuperManagerProfileFlow;
	}
}
