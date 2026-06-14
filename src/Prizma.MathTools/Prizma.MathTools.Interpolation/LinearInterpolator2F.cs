namespace Prizma.MathTools.Interpolation;

public class LinearInterpolator2F : Interpolator2F
{
	private const double Epsilon = 1E-08;

	private int _closestIndex;

	public override int ClosestIndex => _closestIndex;

	public LinearInterpolator2F()
	{
		_closestIndex = -1;
	}

	protected override void Prepare()
	{
		_data?.Sort();
	}

	public override bool Interpolate(double x, out double v)
	{
		if (!_dataState)
		{
			return InterpolateBadState(x, out v);
		}
		if (BisectLocate(x, out var idx))
		{
			v = Interpolate(x, idx);
			_closestIndex = GetClosestIndex(x, idx);
			return true;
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
			v = Interpolate(x, _seqIndex);
			_closestIndex = GetClosestIndex(x, _seqIndex);
			return true;
		}
		v = 0.0;
		_closestIndex = -1;
		return false;
	}

	private double Interpolate(double x, int idx)
	{
		double x2 = _data.GetX(idx);
		double y = _data.GetY(idx);
		idx = checked(idx + 1);
		double x3 = _data.GetX(idx);
		double y2 = _data.GetY(idx);
		double num = x3 - x2;
		if (!(num >= 1E-08))
		{
			return y2;
		}
		return y2 + (x3 - x) * (y - y2) / num;
	}

	private bool InterpolateBadState(double x, out double v)
	{
		IInterpolatorData2F data = _data;
		if (data == null || data.Count != 1 || _data.GetX(0) != x)
		{
			v = 0.0;
			return false;
		}
		v = _data.GetY(0);
		_closestIndex = 0;
		return true;
	}

	private int GetClosestIndex(double x, int idx)
	{
		checked
		{
			double num = 0.5 * (_data.GetX(idx) + _data.GetX(idx + 1));
			if (!(x < num))
			{
				return idx + 1;
			}
			return idx;
		}
	}
}
