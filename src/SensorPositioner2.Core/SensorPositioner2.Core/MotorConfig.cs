using System;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal class MotorConfig
{
	public MotorSwitch Motor { get; }

	public int Step { get; }

	public MotorConfig(MotorSwitch motor, int step)
	{
		if (!Enum.IsDefined(typeof(MotorSwitch), motor) || step <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		Motor = motor;
		Step = step;
	}
}
