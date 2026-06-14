using System;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal class MotorPCBDelayConfig
{
	public bool IsEnabled { get; }

	public MotorSwitch EncoderSwitch { get; }

	public double Step { get; }

	public int ResetThreshold { get; }

	public bool InvertAxis { get; }

	public MotorPCBDelayConfig(bool isEnabled, MotorSwitch encoderSwitch, double step, int resetThreshold, bool invertAxis)
	{
		if (!Enum.IsDefined(typeof(MotorSwitch), encoderSwitch) || !(step >= 0.01) || !(step <= 1000000.0) || resetThreshold <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		IsEnabled = isEnabled;
		EncoderSwitch = encoderSwitch;
		Step = step;
		ResetThreshold = resetThreshold;
		InvertAxis = invertAxis;
	}
}
