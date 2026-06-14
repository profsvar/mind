using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class FarthestPointLocatorType1 : IFarthestPointLocator
{
	public int Index { get; set; }

	public Vertex2F Point { get; set; }

	public bool Locate(List<Vertex2F> data, int from, int to, Line line1, Line line2)
	{
		double a = line1.A;
		double b = line1.B;
		double c = line1.C;
		double a2 = line2.A;
		double b2 = line2.B;
		double c2 = line2.C;
		double num = -1.0;
		Index = -1;
		for (int i = from; i <= to; i = checked(i + 1))
		{
			Vertex2F vertex2F = data[i];
			double num2 = Math.Abs(a * vertex2F.X + b * vertex2F.Y + c);
			num2 += Math.Abs(a2 * vertex2F.X + b2 * vertex2F.Y + c2);
			if (num2 > num)
			{
				num = num2;
				Index = i;
			}
		}
		if (Index >= 0)
		{
			Point = data[Index];
			return true;
		}
		return false;
	}
}
