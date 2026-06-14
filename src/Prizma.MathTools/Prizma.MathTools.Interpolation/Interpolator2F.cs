namespace Prizma.MathTools.Interpolation;

public abstract class Interpolator2F
{
	protected IInterpolatorData2F _data;

	protected bool _dataState;

	protected int _seqIndex;

	public abstract int ClosestIndex { get; }

	public virtual IInterpolatorData2F Data => _data;

	public abstract bool Interpolate(double x, out double v);

	public abstract bool InterpolateSeq(double x, out double v);

	protected abstract void Prepare();

	public virtual void Prepare(IInterpolatorData2F data)
	{
		_data = data;
		_dataState = data != null && data.Count >= 2;
		ResetSeqIndex();
		Prepare();
	}

	public virtual void ResetSeqIndex()
	{
		_seqIndex = 0;
	}

	protected virtual bool BisectLocate(double x, out int idx)
	{
		return BisectLocate(x, 0, checked(_data.Count - 1), out idx);
	}

	protected virtual bool BisectLocate(double x, int lo, int hi, out int idx)
	{
		if (!(x >= _data.GetX(lo)) || !(x <= _data.GetX(hi)))
		{
			idx = 0;
			return false;
		}
		checked
		{
			while (hi - lo > 1)
			{
				int num = hi + lo >> 1;
				if (_data.GetX(num) > x)
				{
					hi = num;
				}
				else
				{
					lo = num;
				}
			}
			idx = lo;
			return true;
		}
	}

	protected virtual bool SeqLocate(double x)
	{
		int num = _seqIndex;
		checked
		{
			if (_data.GetX(num) > x)
			{
				if (num <= 0 || !BisectLocate(x, 0, num, out var idx))
				{
					return false;
				}
				num = idx;
			}
			else
			{
				do
				{
					num++;
				}
				while (num < _data.Count && x > _data.GetX(num));
				if (num == _data.Count)
				{
					num--;
					if (_data.GetX(num) != x)
					{
						return false;
					}
				}
				num--;
			}
			_seqIndex = num;
			return true;
		}
	}
}
