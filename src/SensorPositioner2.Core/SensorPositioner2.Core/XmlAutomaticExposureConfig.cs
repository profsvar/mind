namespace SensorPositioner2.Core;

public class XmlAutomaticExposureConfig
{
	private int _minExposure = 50;

	private int _maxExposure = 10000;

	private byte _lowLimit = 200;

	private byte _highLimit = 230;

	private int _step = 10;

	public string MinExposure
	{
		get
		{
			return _minExposure.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && ExposureParam.ValidateValue(result))
			{
				_minExposure = result;
			}
		}
	}

	public string MaxExposure
	{
		get
		{
			return _maxExposure.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && ExposureParam.ValidateValue(result))
			{
				_maxExposure = result;
			}
		}
	}

	public string LowLimit
	{
		get
		{
			return _lowLimit.ToString();
		}
		set
		{
			if (byte.TryParse(value, out var result))
			{
				_lowLimit = result;
			}
		}
	}

	public string HighLimit
	{
		get
		{
			return _highLimit.ToString();
		}
		set
		{
			if (byte.TryParse(value, out var result))
			{
				_highLimit = result;
			}
		}
	}

	public string Step
	{
		get
		{
			return _step.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && ValidateStep(result))
			{
				_step = result;
			}
		}
	}

	public XmlAutomaticExposureConfig()
	{
	}

	internal XmlAutomaticExposureConfig(AutomaticExposureConfig automaticExposureConfig)
	{
		_minExposure = automaticExposureConfig.MinExposure;
		_maxExposure = automaticExposureConfig.MaxExposure;
		_lowLimit = automaticExposureConfig.LowLimit;
		_highLimit = automaticExposureConfig.HighLimit;
		_step = automaticExposureConfig.Step;
	}

	private static bool ValidateStep(int val)
	{
		if (val > 0)
		{
			return val <= 1000;
		}
		return false;
	}

	internal AutomaticExposureConfig ToAutomaticExposureConfig()
	{
		return new AutomaticExposureConfig(_minExposure, _maxExposure, _lowLimit, _highLimit, _step);
	}
}
