using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PointSmootherAlgo
{
	private class ValueSmoother
	{
		private readonly int _smoothFilterSize;

		private readonly int _medianFilterHalfSize;

		private readonly bool _initialized;

		private readonly double[] _v;

		private readonly double[] _tv;

		private readonly bool[] _isValid;

		private int _validCount;

		private int _n;

		private int _pos;

		private int _posIsValid;

		public ValueSmoother(int smoothFilterSize, int medianFilterHalfSize)
		{
			_smoothFilterSize = smoothFilterSize;
			_medianFilterHalfSize = medianFilterHalfSize;
			if (checked(2 * medianFilterHalfSize) < smoothFilterSize)
			{
				_initialized = true;
				_v = new double[smoothFilterSize];
				_tv = new double[smoothFilterSize];
				_isValid = new bool[smoothFilterSize];
			}
			else
			{
				_initialized = false;
			}
		}

		public double Next(double v)
		{
			if (!_initialized)
			{
				return double.NaN;
			}
			bool flag = DoubleHelper.IsNumber(v);
			checked
			{
				if (flag ^ _isValid[_posIsValid])
				{
					_validCount += (flag ? 1 : (-1));
					_isValid[_posIsValid] = flag;
				}
				if (flag)
				{
					_v[_pos] = v;
					if (_n < _smoothFilterSize)
					{
						_n++;
					}
					_pos++;
					if (_pos == _smoothFilterSize)
					{
						_pos = 0;
					}
				}
				_posIsValid++;
				if (_posIsValid == _smoothFilterSize)
				{
					_posIsValid = 0;
				}
				_ = _smoothFilterSize - _medianFilterHalfSize;
				if (_n < _smoothFilterSize || 2 * _validCount < _smoothFilterSize)
				{
					return double.NaN;
				}
				Array.Copy(_v, _tv, _smoothFilterSize);
				Array.Sort(_tv);
				return CalcAvg();
			}
		}

		private double CalcAvg()
		{
			double num = 0.0;
			int medianFilterHalfSize = _medianFilterHalfSize;
			checked
			{
				int num2 = _smoothFilterSize - _medianFilterHalfSize;
				for (int i = medianFilterHalfSize; i < num2; i++)
				{
					num += _tv[i];
				}
				return num / (double)(num2 - medianFilterHalfSize);
			}
		}
	}

	private readonly ValueSmoother _x;

	private readonly ValueSmoother _y;

	public int SmoothFilterSize { get; }

	public int MedianFilterHalfSize { get; }

	public PointSmootherAlgo(int smoothFilterSize, int medianFilterHalfSize)
	{
		SmoothFilterSize = smoothFilterSize;
		MedianFilterHalfSize = medianFilterHalfSize;
		_x = new ValueSmoother(smoothFilterSize, medianFilterHalfSize);
		_y = new ValueSmoother(smoothFilterSize, medianFilterHalfSize);
	}

	public Vertex2F Next(Vertex2F input)
	{
		double x = _x.Next(input.X);
		double y = _y.Next(input.Y);
		return new Vertex2F(x, y);
	}
}
