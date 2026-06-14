using System;

namespace SensorPositioner2.Core;

internal class AutomaticExposureConfig
{
	public int MinExposure { get; }

	public int MaxExposure { get; }

	public byte LowLimit { get; }

	public byte HighLimit { get; }

	public int Step { get; }

	public AutomaticExposureConfig(int minExposure, int maxExposure, byte lowLimit, byte highLimit, int step)
	{
		if (!ExposureParam.ValidateValue(minExposure) || !ExposureParam.ValidateValue(maxExposure) || step <= 0 || step > 1000)
		{
			throw new ArgumentOutOfRangeException();
		}
		MinExposure = Math.Min(minExposure, maxExposure);
		MaxExposure = Math.Max(minExposure, maxExposure);
		LowLimit = Math.Min(lowLimit, highLimit);
		HighLimit = Math.Max(lowLimit, highLimit);
		Step = step;
	}
}
