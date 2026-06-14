using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class LineToOriginCalculator
{
	public double Calculate(Line line)
	{
		double num = Math.Abs(line.C);
		if (!(line.C / line.A > 0.0))
		{
			return num;
		}
		return 0.0 - num;
	}
}
