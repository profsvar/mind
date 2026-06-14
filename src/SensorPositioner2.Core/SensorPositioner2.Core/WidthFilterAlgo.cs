using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class WidthFilterAlgo
{
	public WidthFilterIO Process(List<Vertex2F> input, WidthFilterParam param)
	{
		if (input == null || param == null)
		{
			throw new ArgumentNullException();
		}
		WidthFilterIO widthFilterIO = new WidthFilterIO();
		input.Sort(Vertex2F.CompareByY);
		double minY = param.MinY;
		double maxY = param.MaxY;
		int num = input.FindIndex((Vertex2F v) => v.Y >= minY);
		int num2 = -1;
		if (num >= 0)
		{
			num2 = input.FindLastIndex((Vertex2F v) => v.Y <= maxY);
		}
		List<Vertex2F> points = ((num2 < 0 || num > num2) ? new List<Vertex2F>() : input.GetRange(num, checked(num2 - num + 1)));
		widthFilterIO.Points = points;
		return widthFilterIO;
	}
}
