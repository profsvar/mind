using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class GapLocatorType1
{
	public int LeftIndex { get; set; }

	public int RightIndex { get; set; }

	public bool Locate(List<Vertex2F> input, int minIdx, int maxIdx, double minGap, double outlierGap)
	{
		int leftIndex = (RightIndex = -1);
		LeftIndex = leftIndex;
		if (minIdx >= maxIdx)
		{
			return false;
		}
		double num2 = -1.0;
		int num3 = -1;
		int num4 = -1;
		double num5 = input[maxIdx].Y - input[minIdx].Y;
		checked
		{
			int val = (int)Math.Floor(num5 / outlierGap);
			for (int num6 = Math.Min(maxIdx - minIdx - 1, val); num6 >= 0; num6--)
			{
				int num7 = minIdx;
				int num8 = num7 + num6 + 1;
				val = maxIdx - num6;
				double num9 = (double)num6 * outlierGap;
				while (num7 < val)
				{
					num5 = input[num8].Y - input[num7].Y;
					double num10 = num5 - num9;
					if (num10 > num2 && num10 >= 0.0 && num5 >= minGap)
					{
						num2 = num10;
						num4 = num7;
						num3 = num6;
					}
					num7++;
					num8++;
				}
			}
			if (num4 < 0)
			{
				return false;
			}
			LeftIndex = num4;
			RightIndex = num4 + num3 + 1;
			return true;
		}
	}
}
