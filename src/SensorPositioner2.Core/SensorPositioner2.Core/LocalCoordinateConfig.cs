using System;

namespace SensorPositioner2.Core;

internal class LocalCoordinateConfig
{
	public double AlphaAngle { get; }

	public double BetaAngle { get; }

	public LocalCoordinateConfig(double alphaAngle, double betaAngle)
	{
		if (!ValidateAngle(alphaAngle) || !ValidateAngle(betaAngle))
		{
			throw new ArgumentOutOfRangeException();
		}
		AlphaAngle = alphaAngle;
		BetaAngle = betaAngle;
	}

	public static bool ValidateAngle(double val)
	{
		if (val >= -90.0)
		{
			return val <= 90.0;
		}
		return false;
	}
}
