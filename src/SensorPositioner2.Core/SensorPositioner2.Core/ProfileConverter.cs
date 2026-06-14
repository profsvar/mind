using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.MathTools.Interpolation;

namespace SensorPositioner2.Core;

internal class ProfileConverter
{
	private readonly Interpolator2F _interpolator;

	private readonly double[] _x;

	private readonly double _halfStep;

	private readonly double _coeff;

	public double Distance { get; }

	public double MinWidth { get; }

	public double MaxWidth { get; }

	public int PointsCount { get; }

	public double Step { get; }

	public ProfileConverter(double distance, double minWidth, double maxWidth, int pointsCount, Interpolator2F interpolator)
	{
		_interpolator = interpolator ?? throw new ArgumentNullException();
		checked
		{
			double num = (maxWidth - minWidth) / (double)(pointsCount - 1);
			if (!DoubleHelper.IsPositive(distance) || !DoubleHelper.IsPositive(num) || pointsCount <= 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			Distance = distance;
			MinWidth = minWidth;
			MaxWidth = maxWidth;
			PointsCount = pointsCount;
			Step = num;
			_halfStep = 0.5 * num;
			_coeff = 65535.0 / distance;
			_x = new double[pointsCount];
			for (int i = 0; i < pointsCount; i++)
			{
				_x[i] = minWidth + (double)i * num;
			}
		}
	}

	public ushort[] Convert(List<Vertex2F> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		ushort[] array = new ushort[PointsCount];
		if (data.Count == 0)
		{
			return array;
		}
		Vertex2FInvInterpolatorData vertex2FInvInterpolatorData = new Vertex2FInvInterpolatorData(data);
		_interpolator.Prepare(vertex2FInvInterpolatorData);
		for (int i = 0; i < PointsCount; i = checked(i + 1))
		{
			double num = _x[i];
			if (_interpolator.InterpolateSeq(num, out var v) && Math.Abs(vertex2FInvInterpolatorData.GetX(_interpolator.ClosestIndex) - num) <= _halfStep)
			{
				array[i] = convertValue(v);
			}
		}
		return array;
	}

	private ushort convertValue(double value)
	{
		double value2 = Math.Round(value * _coeff);
		int intValue = 0;
		if (DoubleHelper.TryTruncateToInt32(value2, ref intValue))
		{
			if (intValue < 1)
			{
				return 1;
			}
			if (intValue > 65535)
			{
				return ushort.MaxValue;
			}
			return checked((ushort)intValue);
		}
		return 0;
	}
}
