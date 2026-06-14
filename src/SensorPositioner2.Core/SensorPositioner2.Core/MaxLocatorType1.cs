using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class MaxLocatorType1
{
	internal struct Location
	{
		public static readonly Location EmptyLocation = new Location(0, 0.0, isEmpty: true);

		public int Index { get; }

		public double Response { get; }

		public bool IsEmpty { get; }

		public Location(int index, double response, bool isEmpty = false)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			Index = index;
			Response = response;
			IsEmpty = isEmpty;
		}
	}

	private const int N = 12;

	private readonly List<double> _peakValues = new List<double>(100);

	private readonly List<int> _peakIndexes = new List<int>(100);

	private readonly IterativeStDev2F _iterativeStDev = new IterativeStDev2F();

	public Location Top1 { get; set; }

	public Location Top2 { get; set; }

	public double Level { get; set; }

	public bool Locate(List<Vertex2F> input, int from, int count, double shoulderRatio, double sensitivity)
	{
		FillPeaks(input, from, count);
		Location location = ExtractTop(input, shoulderRatio);
		Location location2 = ExtractTop(input, shoulderRatio);
		_peakValues.Sort((double u, double v) => Math.Abs(v).CompareTo(Math.Abs(u)));
		int num = Math.Min(_peakValues.Count, 12);
		_iterativeStDev.Reset();
		for (int i = 0; i < num; i = checked(i + 1))
		{
			double num2 = Math.Abs(_peakValues[i]);
			if (num2 != 0.0)
			{
				_iterativeStDev.Add(num2);
			}
		}
		double num3 = 1.96 * _iterativeStDev.StDev / Math.Sqrt(_iterativeStDev.Count);
		double num4 = _iterativeStDev.Mean + num3;
		num4 *= sensitivity;
		Top1 = ((location.IsEmpty || location.Response < num4) ? Location.EmptyLocation : location);
		Top2 = ((location2.IsEmpty || location2.Response < num4) ? Location.EmptyLocation : location2);
		Level = (DoubleHelper.IsNumber(num4) ? num4 : 0.0);
		return true;
	}

	private void FillPeaks(List<Vertex2F> input, int from, int count)
	{
		_peakIndexes.Clear();
		_peakValues.Clear();
		checked
		{
			int num = from + 1;
			double num2 = input[from].X;
			int item = num;
			bool flag = num2 >= 0.0;
			int num3 = 1;
			while (num3 < count)
			{
				double x = input[num].X;
				if ((x < num2) ^ flag)
				{
					num2 = x;
					item = num;
				}
				else if ((x >= 0.0) ^ flag)
				{
					_peakValues.Add(num2);
					_peakIndexes.Add(item);
					num2 = x;
					item = num;
					flag = !flag;
				}
				num3++;
				num++;
			}
			_peakValues.Add(num2);
			_peakIndexes.Add(item);
		}
	}

	private Location ExtractTop(List<Vertex2F> input, double shoulderRatio)
	{
		int num = LocateMax(_peakValues);
		if (num < 0)
		{
			return Location.EmptyLocation;
		}
		double num2 = _peakValues[num];
		if (num2 == 0.0)
		{
			return Location.EmptyLocation;
		}
		checked
		{
			double left = ((num > 0) ? _peakValues[num - 1] : 0.0);
			double right = ((num < _peakValues.Count - 1) ? _peakValues[num + 1] : 0.0);
			int num3 = CheckShoulders(left, num2, right, shoulderRatio);
			int index = num3 switch
			{
				1 => LocateMidShoulder(input, _peakIndexes[num - 1], _peakIndexes[num]), 
				2 => LocateMidShoulder(input, _peakIndexes[num], _peakIndexes[num + 1]), 
				_ => _peakIndexes[num], 
			};
			if (num < 0)
			{
				return Location.EmptyLocation;
			}
			int num4 = num - ((num3 != 1) ? 1 : 2);
			int val = num4 + ((num3 == 0) ? 3 : 4);
			int num5 = Math.Max(num4, 0);
			val = Math.Min(val, _peakValues.Count);
			for (int i = num5; i < val; i++)
			{
				_peakValues[i] = 0.0;
			}
			return new Location(index, Math.Abs(num2));
		}
	}

	private int LocateMax(List<double> input)
	{
		int result = -1;
		double num = double.NegativeInfinity;
		int count = input.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			double num2 = Math.Abs(input[i]);
			if (num2 > num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private int LocateMidShoulder(List<Vertex2F> input, int startIdx, int endIdx)
	{
		int result = -1;
		double num = double.PositiveInfinity;
		for (int i = startIdx; i <= endIdx; i = checked(i + 1))
		{
			double num2 = Math.Abs(input[i].X);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private int CheckShoulders(double left, double max, double right, double shoulderRatio)
	{
		bool num = max > 0.0;
		max *= 0.0 - shoulderRatio;
		bool flag;
		bool flag2;
		if (num)
		{
			flag = left < max;
			flag2 = right < max;
		}
		else
		{
			flag = left > max;
			flag2 = right > max;
		}
		if (flag ^ flag2)
		{
			if (!flag)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}
}
