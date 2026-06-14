using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PlaneSplitter
{
	public List<Vertex2F> FirstSet { get; set; }

	public List<Vertex2F> SecondSet { get; set; }

	public void SplitByLine(List<Vertex2F> input, Line line)
	{
		int count = input.Count;
		FirstSet = new List<Vertex2F>(count);
		SecondSet = new List<Vertex2F>(count);
		if (!line.IsValid)
		{
			return;
		}
		double[] lineParam = line.LineParam;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			Vertex2F item = input[i];
			double num = lineParam[0] * (item.Y - lineParam[3]) - lineParam[1] * (item.X - lineParam[2]);
			if (num >= 0.0)
			{
				FirstSet.Add(item);
			}
			if (num <= 0.0)
			{
				SecondSet.Add(item);
			}
		}
	}

	public int CheckSet(Vertex2F point, Line line)
	{
		if (line.IsValid)
		{
			double[] lineParam = line.LineParam;
			double num = lineParam[0] * (point.Y - lineParam[3]) - lineParam[1] * (point.X - lineParam[2]);
			if (num > 0.0)
			{
				return 1;
			}
			if (num < 0.0)
			{
				return -1;
			}
			if (num == 0.0)
			{
				return 0;
			}
		}
		return -2;
	}
}
