using System;
using Prizma.Base;
using Prizma.MathTools.Interpolation;

namespace SensorPositioner2.Core;

internal class LS2DSensorInterpolator2F : Interpolator2F
{
	private const double Epsilon = 1E-08;

	private readonly double _nearestMaxDistance;

	private int _closestIndex;

	public override int ClosestIndex => _closestIndex;

	public LS2DSensorInterpolator2F(double nearestMaxDistance)
	{
		if (!DoubleHelper.IsPositiveOrZero(nearestMaxDistance))
		{
			throw new ArgumentOutOfRangeException();
		}
		_nearestMaxDistance = nearestMaxDistance;
		_closestIndex = -1;
	}

	protected override void Prepare()
	{
		if (_data != null)
		{
			_data.Sort();
		}
	}

	public override bool Interpolate(double x, out double v)
	{
		if (!_dataState)
		{
			return InterpolateBadState(x, out v);
		}
		if (BisectLocate(x, out var idx))
		{
			return Interpolate(x, idx, out v, out _closestIndex);
		}
		v = 0.0;
		_closestIndex = -1;
		return false;
	}

	public override bool InterpolateSeq(double x, out double v)
	{
		if (!_dataState)
		{
			return InterpolateBadState(x, out v);
		}
		if (SeqLocate(x))
		{
			return Interpolate(x, _seqIndex, out v, out _closestIndex);
		}
		v = 0.0;
		_closestIndex = -1;
		return false;
	}

	private bool Interpolate(double x, int idx, out double v, out int closestIndex)
	{
		double x2 = _data.GetX(idx);
		double y = _data.GetY(idx);
		checked
		{
			double x3 = _data.GetX(idx + 1);
			double y2 = _data.GetY(idx + 1);
			double num = x - x2;
			double num2 = x3 - x;
			if (num <= num2)
			{
				closestIndex = idx;
				v = y;
				return num <= _nearestMaxDistance;
			}
			closestIndex = idx + 1;
			v = y2;
			return num2 <= _nearestMaxDistance;
		}
	}

	private bool InterpolateBadState(double x, out double v)
	{
		if (_data == null)
		{
			throw new InvalidOperationException();
		}
		if (_data.Count == 1 && _data.GetX(0) == x)
		{
			v = _data.GetY(0);
			_closestIndex = 0;
			return true;
		}
		v = 0.0;
		return false;
	}
}
