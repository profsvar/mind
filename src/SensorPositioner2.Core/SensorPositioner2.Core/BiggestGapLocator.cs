using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class BiggestGapLocator
{
	public bool IsFound { get; set; }

	public int Index { get; set; }

	public Vertex2F Middle { get; set; }

	public void Locate(List<Vertex2F> data, double minGap)
	{
		IsFound = false;
		double num = -1.0;
		int count = data.Count;
		if (count == 0)
		{
			return;
		}
		double num2 = data[0].Y;
		checked
		{
			for (int i = 1; i < count; i++)
			{
				double y = data[i].Y;
				double num3 = y - num2;
				num2 = y;
				if (num3 > num)
				{
					num = num3;
					Index = i;
				}
			}
			if (!(num < minGap))
			{
				Middle = data[Index].Add(data[Index - 1]).Scale(0.5);
				IsFound = true;
			}
		}
	}
}
