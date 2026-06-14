using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class LineEdgeLocator
{
	public int Index { get; set; }

	public bool Locate1(IListExtractor listExtractor, Line line, int groupSize, double threshold)
	{
		double a = line.A;
		double b = line.B;
		double c = line.C;
		int num = 0;
		checked
		{
			Vertex2F item;
			while (num < groupSize && listExtractor.TryGetNextItem(out item))
			{
				num = ((Math.Abs(a * item.X + b * item.Y + c) <= threshold) ? (num + 1) : 0);
			}
			if (num == groupSize)
			{
				Index = listExtractor.Index + (listExtractor.IsForward ? (-groupSize) : (groupSize - 1));
				return true;
			}
			return false;
		}
	}

	public bool Locate2(IListExtractor listExtractor, Line line, int groupSize, double threshold)
	{
		double a = line.A;
		double b = line.B;
		double c = line.C;
		int num = groupSize;
		bool flag = false;
		checked
		{
			Vertex2F item;
			while (num > 0 && listExtractor.TryGetNextItem(out item))
			{
				if (Math.Abs(a * item.X + b * item.Y + c) <= threshold)
				{
					num = groupSize;
					Index = listExtractor.Index;
					flag = true;
				}
				else
				{
					num--;
				}
			}
			if (unchecked(listExtractor.IsForward && flag))
			{
				Index--;
			}
			return num == 0;
		}
	}

	public bool Locate3(IListExtractor listExtractor, Line line, int groupSize, double threshold, int outliers)
	{
		int[] array = new int[outliers];
		double a = line.A;
		double b = line.B;
		double c = line.C;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		checked
		{
			Vertex2F item;
			while (num < groupSize && listExtractor.TryGetNextItem(out item))
			{
				if (Math.Abs(a * item.X + b * item.Y + c) <= threshold)
				{
					num++;
					num2++;
				}
				else if (num3 < outliers)
				{
					if (num2 > 0)
					{
						array[num3] = num2;
						num2++;
						num3++;
					}
				}
				else if (outliers > 0)
				{
					int num4 = array[0];
					int i;
					for (i = 1; i < num3 && array[i] == num4 + i; i++)
					{
					}
					num -= num4;
					num2 -= num4 + i;
					int j = i;
					int num5 = 0;
					for (; j < num3; j++)
					{
						array[num5] = array[j] - (num4 + i);
						num5++;
					}
					num3 -= i;
					if (num2 > 0)
					{
						array[num3] = num2;
						num2++;
						num3++;
					}
				}
				else
				{
					num = (num2 = 0);
				}
			}
			if (num == groupSize)
			{
				Index = listExtractor.Index + (listExtractor.IsForward ? (-num2) : (num2 - 1));
				return true;
			}
			return false;
		}
	}
}
