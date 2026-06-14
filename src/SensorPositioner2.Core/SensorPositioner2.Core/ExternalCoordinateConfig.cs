using System;

namespace SensorPositioner2.Core;

internal class ExternalCoordinateConfig
{
	public int Angle { get; }

	public bool IsLeftHanded { get; }

	public ExternalCoordinateConfig(int angle, bool isLeftHanded)
	{
		if (!ValidateAngle(angle))
		{
			throw new ArgumentOutOfRangeException();
		}
		Angle = angle;
		IsLeftHanded = isLeftHanded;
	}

	public static bool ValidateAngle(int val)
	{
		if (val >= -180 && val <= 180)
		{
			return val % 90 == 0;
		}
		return false;
	}
}
