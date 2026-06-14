namespace Prizma.MathTools;

public class IterativeMean2F
{
	protected double _mean;

	protected int _count;

	public virtual double Mean
	{
		get
		{
			if (_count <= 0)
			{
				return double.NaN;
			}
			return _mean;
		}
	}

	public virtual int Count => _count;

	public virtual void Add(int v)
	{
		checked
		{
			_count++;
			_mean += ((double)v - _mean) / (double)_count;
		}
	}

	public virtual void Add(double v)
	{
		checked
		{
			_count++;
			_mean += (v - _mean) / (double)_count;
		}
	}

	public virtual void Reset()
	{
		_mean = 0.0;
		_count = 0;
	}
}
