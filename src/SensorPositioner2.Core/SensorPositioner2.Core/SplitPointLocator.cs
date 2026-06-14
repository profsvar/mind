using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class SplitPointLocator
{
	public int Index { get; set; }

	public bool LocateByY(List<Vertex2F> input, Vertex2F point)
	{
		double y = point.Y;
		if (DoubleHelper.IsNumber(y))
		{
			Index = input.FindIndex((Vertex2F v) => v.Y >= y);
		}
		else
		{
			Index = -1;
		}
		return Index > 0;
	}
}
