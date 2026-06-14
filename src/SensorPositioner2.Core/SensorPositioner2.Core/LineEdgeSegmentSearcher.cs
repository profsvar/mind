using System;
using System.Collections.Generic;
using System.Linq;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class LineEdgeSegmentSearcher
{
	public const int MinSegments = 3;

	public const int MinInitialPoints = 80;

	private readonly double _WelschCoeff;

	public Line Line { get; set; }

	public int Index { get; set; }

	public LineEdgeSegmentSearcher(double WelschCoeff)
	{
		_WelschCoeff = WelschCoeff;
	}

	public bool Search(IListExtractor listExtractor, int segment, double threshold, int maxSegments = 0, int mandatoryCount = -1)
	{
		Line = null;
		Index = -1;
		if (maxSegments == 0)
		{
			maxSegments = int.MaxValue;
		}
		List<Vertex2F> list = new List<Vertex2F>(listExtractor.Left);
		int num = segment >> 1;
		int num2 = segment << 1;
		checked
		{
			int num3 = Math.Max(80, num2 - num);
			List<Vertex2F> next = listExtractor.GetNext(num3 + num);
			if (next == null)
			{
				return false;
			}
			num3 = Math.Min(next.Count, num3);
			Vertex2F[] array = new Vertex2F[num3];
			next.CopyTo(0, array, 0, num3);
			if (!FitLine.Calculate(array, DistanceType.WELSCH, _WelschCoeff, 0.01, 0.01, out var line))
			{
				return false;
			}
			list.AddRange(next);
			int num4 = 0;
			int num5 = (int)Math.Round((double)num3 / (double)segment);
			bool[] array2 = new bool[2 * segment];
			while ((next = listExtractor.GetNext(segment)) != null)
			{
				list.AddRange(next);
				int num6 = list.Count - num2;
				int num7 = 0;
				while (num6 < list.Count)
				{
					array2[num7] = line.GetDistance(list[num6]) > threshold;
					num6++;
					num7++;
				}
				num3 = array2.Count((bool v) => v);
				if (num3 > num && CheckSubgroupExist(array2, segment, num + 1, out var index) && listExtractor.Taken >= mandatoryCount)
				{
					num4 = -num2 + index;
					break;
				}
				if (num5 >= maxSegments)
				{
					num3 = Math.Min(segment, next.Count + num);
					list.RemoveRange(0, num3);
				}
				else
				{
					num5++;
				}
				num3 = list.Count - Math.Max(next.Count - segment + num, 0);
				if (!RecalcLine(line, list, num3, out var newLine))
				{
					return false;
				}
				line = newLine;
			}
			Line = line;
			if (next == null)
			{
				return false;
			}
			Index = (listExtractor.IsForward ? (listExtractor.Index + num4) : (listExtractor.Index - num4 - 1));
			return true;
		}
	}

	private static bool CheckSubgroupExist(bool[] data, int n, int m, out int index)
	{
		int num = 0;
		checked
		{
			for (int i = 0; i < n; i++)
			{
				if (data[i])
				{
					num++;
				}
			}
			index = 0;
			if (num >= m)
			{
				return true;
			}
			for (int i = n; i < data.Length; i++)
			{
				if (!(data[i] ^ data[i - n]))
				{
					continue;
				}
				if (data[i])
				{
					num++;
					if (num >= m)
					{
						index = i - n + 1;
						return true;
					}
				}
				else
				{
					num--;
				}
			}
			return false;
		}
	}

	public bool SearchBothEnds(IListExtractor listExtractor, int n, double threshold)
	{
		Line = null;
		Index = -1;
		List<Vertex2F> list = new List<Vertex2F>(listExtractor.Left);
		checked
		{
			List<Vertex2F> next;
			for (int i = 0; i < 3; i++)
			{
				if ((next = listExtractor.GetNext(n)) == null)
				{
					return false;
				}
				list.AddRange(next);
			}
			Line line;
			while (true)
			{
				if (list.Count < 3 * n)
				{
					return false;
				}
				if (!FitLine.Calculate(list.ToArray(), DistanceType.WELSCH, _WelschCoeff, 0.01, 0.01, out line))
				{
					return false;
				}
				if (CalcNearPercent(line, list, threshold) >= 0.8)
				{
					break;
				}
				list.RemoveRange(0, n);
				if ((next = listExtractor.GetNext(n)) == null)
				{
					return false;
				}
				list.AddRange(next);
			}
			int index = listExtractor.Index;
			while ((next = listExtractor.GetNext(n)) != null && !(CalcNearPercent(line, next, threshold) < 0.5))
			{
				list.AddRange(next);
				if (!RecalcLine(line, list, list.Count, out var newLine))
				{
					return false;
				}
				line = newLine;
				index = listExtractor.Index;
			}
			Line = line;
			if (next == null)
			{
				return false;
			}
			Index = (listExtractor.IsForward ? index : (index - 1));
			return true;
		}
	}

	private bool RecalcLine(Line line, List<Vertex2F> data, int count, out Line newLine)
	{
		double[] array = new double[count];
		double a = line.A;
		double b = line.B;
		double c = line.C;
		double num = 1.0 / _WelschCoeff;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				Vertex2F vertex2F = data[i];
				double num2 = Math.Abs(a * vertex2F.X + b * vertex2F.Y + c);
				num2 *= num;
				array[i] = Math.Exp((0.0 - num2) * num2);
			}
			double num3 = 0.0;
			for (int i = 0; i < count; i++)
			{
				num3 += array[i];
			}
			num3 = 1.0 / num3;
			if (DoubleHelper.IsNumber(num3))
			{
				for (int i = 0; i < count; i++)
				{
					array[i] *= num3;
				}
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					array[i] = 1.0;
				}
			}
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			num3 = 0.0;
			for (int i = 0; i < count; i++)
			{
				Vertex2F vertex2F2 = data[i];
				double num9 = array[i] * vertex2F2.X;
				double num10 = array[i] * vertex2F2.Y;
				num4 += num9;
				num5 += num10;
				num6 += num9 * vertex2F2.X;
				num7 += num10 * vertex2F2.Y;
				num8 += num9 * vertex2F2.Y;
				num3 += array[i];
			}
			num3 = 1.0 / num3;
			num4 *= num3;
			num5 *= num3;
			num6 *= num3;
			num7 *= num3;
			num8 *= num3;
			double num11 = num6 - num4 * num4;
			double num12 = num7 - num5 * num5;
			double num13 = num8 - num4 * num5;
			double num14 = Math.Atan2(2.0 * num13, num11 - num12) / 2.0;
			newLine = new Line(new double[4]
			{
				Math.Cos(num14),
				Math.Sin(num14),
				num4,
				num5
			});
			return newLine.IsValid;
		}
	}

	private double CalcNearPercent(Line line, List<Vertex2F> data, double distance)
	{
		return (double)line.CountPointsNearby(data, distance) / (double)data.Count;
	}
}
