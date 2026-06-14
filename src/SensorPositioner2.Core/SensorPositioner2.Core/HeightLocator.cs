using System.Collections.Generic;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class HeightLocator
{
	public double Height { get; set; }

	public bool Locate(IList<Vertex2F> data, int numOfPointsToAverageOut, bool searchMin)
	{
		Height = double.NaN;
		int count = data.Count;
		List<double> list = new List<double>(count);
		foreach (Vertex2F datum in data)
		{
			list.Add(datum.X);
		}
		if (numOfPointsToAverageOut < count)
		{
			list.Sort();
			int index = ((!searchMin) ? checked(count - numOfPointsToAverageOut) : 0);
			list = list.GetRange(index, numOfPointsToAverageOut);
		}
		double param = WeightedAvg.CalculateWelschCoeff(list, 0.5, 0.8);
		if (WeightedAvg.Calculate(list, DistanceType.WELSCH, param, 1E-05, out var avg))
		{
			Height = avg;
			return true;
		}
		return false;
	}
}
