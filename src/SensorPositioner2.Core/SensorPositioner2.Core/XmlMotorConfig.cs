using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

public class XmlMotorConfig
{
	private const int MinSwitch = 1;

	private const int MaxSwitch = 3;

	private int _switch = 1;

	private int _step = 5120;

	public string Switch
	{
		get
		{
			return _switch.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && ValidateSwitch(result))
			{
				_switch = result;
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
			if (int.TryParse(value, out var result) && result > 0 && result < 100000)
			{
				_step = result;
			}
		}
	}

	public XmlMotorConfig()
	{
	}

	internal XmlMotorConfig(MotorConfig motorConfig)
	{
		_switch = (int)checked(motorConfig.Motor + 1);
		_step = motorConfig.Step;
	}

	private static bool ValidateSwitch(int val)
	{
		if (val >= 1)
		{
			return val <= 3;
		}
		return false;
	}

	internal MotorConfig ToMotorConfig()
	{
		return new MotorConfig((MotorSwitch)checked(_switch - 1), _step);
	}
}
