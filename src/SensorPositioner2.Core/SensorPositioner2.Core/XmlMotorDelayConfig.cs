using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

public class XmlMotorDelayConfig
{
	private const int MinSwitch = 1;

	private const int MaxSwitch = 3;

	private bool _isEnabled;

	private int _encoderSwitch = 1;

	private decimal _step = 1000m;

	private int _resetThreshold = 50000;

	private bool _invertAxis;

	public string IsEnabled
	{
		get
		{
			return _isEnabled.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_isEnabled = result;
			}
		}
	}

	public string EncoderSwitch
	{
		get
		{
			return _encoderSwitch.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && ValidateSwitch(result))
			{
				_encoderSwitch = result;
			}
		}
	}

	public string Step
	{
		get
		{
			return Convertion.Decimal2String(_step);
		}
		set
		{
			if (Convertion.String2Decimal(value, out var outValue) && ValidateStep(outValue))
			{
				_step = outValue;
			}
		}
	}

	public string ResetThreshold
	{
		get
		{
			return _resetThreshold.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result > 0)
			{
				_resetThreshold = result;
			}
		}
	}

	public string InvertAxis
	{
		get
		{
			return _invertAxis.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_invertAxis = result;
			}
		}
	}

	public XmlMotorDelayConfig()
	{
	}

	internal XmlMotorDelayConfig(MotorPCBDelayConfig motorDelayConfig)
	{
		_isEnabled = motorDelayConfig.IsEnabled;
		_encoderSwitch = (int)checked(motorDelayConfig.EncoderSwitch + 1);
		_step = (decimal)motorDelayConfig.Step;
		_resetThreshold = motorDelayConfig.ResetThreshold;
		_invertAxis = motorDelayConfig.InvertAxis;
	}

	private static bool ValidateSwitch(int val)
	{
		if (val >= 1)
		{
			return val <= 3;
		}
		return false;
	}

	private static bool ValidateStep(decimal val)
	{
		if (val >= 0.01m)
		{
			return val <= 1000000m;
		}
		return false;
	}

	internal MotorPCBDelayConfig ToMotorPCBDelayConfig()
	{
		return new MotorPCBDelayConfig(_isEnabled, (MotorSwitch)checked(_encoderSwitch - 1), (double)_step, _resetThreshold, _invertAxis);
	}
}
