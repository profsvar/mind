using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class LineApproximator
{
	private readonly double _WelschCoeff;

	private Line _line;

	public Line Line
	{
		get
		{
			return _line;
		}
		set
		{
			_line = value;
		}
	}

	public LineApproximator(double WelschCoeff)
	{
		_WelschCoeff = WelschCoeff;
	}

	public bool Approximate(IListExtractor listExtractor, Line line, double threshold)
	{
		List<Vertex2F> list = new List<Vertex2F>(listExtractor.Left);
		double a = line.A;
		double b = line.B;
		double c = line.C;
		Vertex2F item;
		while (listExtractor.TryGetNextItem(out item))
		{
			if (Math.Abs(a * item.X + b * item.Y + c) <= threshold)
			{
				list.Add(item);
			}
		}
		return FitLine.Calculate(list.ToArray(), DistanceType.WELSCH, _WelschCoeff, 0.01, 0.01, out _line);
	}

	public bool Approximate(IListExtractor listExtractor)
	{
		Vertex2F[] array = new Vertex2F[listExtractor.Left];
		int num = 0;
		Vertex2F item;
		while (listExtractor.TryGetNextItem(out item))
		{
			array[num] = item;
			num = checked(num + 1);
		}
		return FitLine.Calculate(array, DistanceType.WELSCH, _WelschCoeff, 0.01, 0.01, out _line);
	}
}
