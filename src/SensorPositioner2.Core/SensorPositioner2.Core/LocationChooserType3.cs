using System.Collections.Generic;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class LocationChooserType3
{
	public Vertex2F Point { get; set; }

	public List<Vertex2F> Points { get; set; }

	public bool Choose(IList<Vertex2F> data, Line leftLimit, Line rightLimit, Line middleLine, int numOfPointsToAverageOut)
	{
		Points = getPointsBetween(data, leftLimit, rightLimit);
		Point = getPoint(Points, middleLine, numOfPointsToAverageOut);
		return Point.IsValid;
	}

	private static List<Vertex2F> getPointsBetween(IList<Vertex2F> data, Line leftLimit, Line rightLimit)
	{
		Vertex2F vertex2F = leftLimit.Direction;
		Vertex2F point = leftLimit.Point;
		Vertex2F vertex2F2 = rightLimit.Direction;
		Vertex2F point2 = rightLimit.Point;
		if (vertex2F.X < 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		if (vertex2F2.X > 0.0)
		{
			vertex2F2 = vertex2F2.Negate();
		}
		List<Vertex2F> list = new List<Vertex2F>();
		foreach (Vertex2F datum in data)
		{
			if (vertex2F.CrossProduct(datum.Sub(point)) >= 0.0 && vertex2F2.CrossProduct(datum.Sub(point2)) >= 0.0)
			{
				list.Add(datum);
			}
		}
		return list;
	}

	private static Vertex2F getPoint(IList<Vertex2F> data, Line line, int numOfPointsToAverageOut)
	{
		int count = data.Count;
		List<double> list = new List<double>(count);
		Vertex2F point = line.Point;
		Vertex2F vertex2F = line.Direction.Normalize();
		if (vertex2F.X < 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		double avg;
		foreach (Vertex2F datum in data)
		{
			Vertex2F v = datum.Sub(point);
			avg = vertex2F.DotProduct(v);
			list.Add(avg);
		}
		list.Sort((double a, double b) => b.CompareTo(a));
		if (count < numOfPointsToAverageOut)
		{
			numOfPointsToAverageOut = count;
		}
		list = list.GetRange(0, numOfPointsToAverageOut);
		double param = WeightedAvg.CalculateWelschCoeff(list, 0.5, 0.8);
		if (WeightedAvg.Calculate(list, DistanceType.WELSCH, param, 1E-05, out avg))
		{
			return point.Add(vertex2F.Scale(avg));
		}
		return Vertex2F.Invalid;
	}
}
