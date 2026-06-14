using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class FarthestPointLocatorType3 : IFarthestPointLocator
{
	private readonly ReusableArray<double> _distance1DataStore = new ReusableArray<double>();

	private readonly ReusableArray<double> _distance2DataStore = new ReusableArray<double>();

	private readonly ReusableArray<bool> _isInThreshold1DataStore = new ReusableArray<bool>();

	private readonly ReusableArray<bool> _isInThreshold2DataStore = new ReusableArray<bool>();

	private readonly ReusableArray<int> _candidateIndexDataStore = new ReusableArray<int>();

	public int Index { get; set; }

	public Vertex2F Point { get; set; }

	public bool Locate(int size, double threshold, List<Vertex2F> data, int from, int to, Line line1, Line line2)
	{
		Index = -1;
		checked
		{
			int num = to - from + 1;
			if (num <= 0 || size <= 0 || size > num)
			{
				return false;
			}
			_distance1DataStore.EnsureMinSize(num);
			_distance2DataStore.EnsureMinSize(num);
			_isInThreshold1DataStore.EnsureMinSize(num);
			_isInThreshold2DataStore.EnsureMinSize(num);
			_candidateIndexDataStore.EnsureMinSize(num);
			double[] data2 = _distance1DataStore.Data;
			double[] data3 = _distance2DataStore.Data;
			bool[] data4 = _isInThreshold1DataStore.Data;
			bool[] data5 = _isInThreshold2DataStore.Data;
			int[] data6 = _candidateIndexDataStore.Data;
			fillDistances(data, from, num, line1, data2);
			fillDistances(data, from, num, line2, data3);
			fillIsInThreshold(data2, num, threshold, data4);
			fillIsInThreshold(data3, num, threshold, data5);
			int num2 = 0;
			int num3 = 0;
			int i;
			for (i = 0; i < size; i++)
			{
				if (data4[i])
				{
					num2++;
				}
				if (data5[i])
				{
					num3++;
				}
			}
			int num4 = num2;
			int num5 = num3;
			int num6 = num4 + num5;
			int num7 = Math.Max(num4, num5);
			int num8 = 1;
			data6[0] = 0;
			int num9 = 0;
			i = size;
			while (i < num)
			{
				if (data4[i])
				{
					num2++;
				}
				if (data4[num9])
				{
					num2--;
				}
				if (data5[i])
				{
					num3++;
				}
				if (data5[num9])
				{
					num3--;
				}
				int num10 = num2 + num3;
				if (num10 < num6 || (num10 == num6 && Math.Max(num2, num3) < num7))
				{
					num6 = num10;
					num7 = Math.Max(num2, num3);
					data6[0] = num9 + 1;
					num8 = 1;
				}
				else if (num10 == num6)
				{
					data6[num8] = num9 + 1;
					num8++;
				}
				i++;
				num9++;
			}
			for (i = 0; i < num; i++)
			{
				double val = (data4[i] ? double.MaxValue : data2[i]);
				double val2 = (data5[i] ? double.MaxValue : data3[i]);
				data2[i] = Math.Min(val, val2);
			}
			int num11 = findMinIdx(data2, data6[0], size);
			double num12 = data2[num11];
			for (i = 1; i < num8; i++)
			{
				num9 = findMinIdx(data2, data6[i], size);
				double num13 = data2[num9];
				if (num13 > num12)
				{
					num12 = num13;
					num11 = num9;
				}
			}
			Index = from + num11;
			Point = data[Index];
			return true;
		}
	}

	private static void fillDistances(List<Vertex2F> data, int from, int count, Line line, double[] distance)
	{
		double a = line.A;
		double b = line.B;
		double c = line.C;
		int num = from;
		int num2 = 0;
		checked
		{
			while (num2 < count)
			{
				Vertex2F vertex2F = data[num];
				distance[num2] = Math.Abs(a * vertex2F.X + b * vertex2F.Y + c);
				num2++;
				num++;
			}
		}
	}

	private static void fillIsInThreshold(double[] distance, int count, double threshold, bool[] isInThreshold)
	{
		for (int i = 0; i < count; i = checked(i + 1))
		{
			isInThreshold[i] = distance[i] <= threshold;
		}
	}

	private static int findMinIdx(double[] distance, int from, int count)
	{
		double num = distance[from];
		int result = from;
		checked
		{
			from++;
			int num2 = 1;
			while (num2 < count)
			{
				double num3 = distance[from];
				if (num3 < num)
				{
					num = num3;
					result = from;
				}
				num2++;
				from++;
			}
			return result;
		}
	}
}
