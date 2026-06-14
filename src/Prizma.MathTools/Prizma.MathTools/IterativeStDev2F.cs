using System;

namespace Prizma.MathTools;

public class IterativeStDev2F : IterativeMean2F
{
	private double _s;

	public double Variance
	{
		get
		{
			if (_count == 0)
			{
				return double.NaN;
			}
			if (_count <= 1)
			{
				return 0.0;
			}
			return _s / (double)checked(_count - 1);
		}
	}

	public double StDev => Math.Sqrt(Variance);

	public override void Add(int v)
	{
		double mean = _mean;
		base.Add(v);
		_s += ((double)v - mean) * ((double)v - _mean);
	}

	public override void Add(double v)
	{
		double mean = _mean;
		base.Add(v);
		_s += (v - mean) * (v - _mean);
	}

	public override void Reset()
	{
		base.Reset();
		_s = 0.0;
	}
}
