using System;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class LinearRegressionAlgo
{
	private const int MaxBufferSize = 10240;

	private const int StartBufferSize = 128;

	private const int BufferSlopeValue = 1024;

	private const int MinLinePoints = 10;

	private readonly double _WelschCoeff;

	private double[] _x;

	private double[] _y;

	private Vertex2F[] _v;

	private bool[] _valid;

	private int _currentSize;

	private double _windowSize;

	private bool _isEmpty;

	private bool _isWrapping;

	private double _minValidPercent;

	private Line _currentLine;

	private double _currentLineX;

	private int _startPos;

	private int _pos;

	private int _validCount;

	private int _pointsCount;

	public double MinValidPercent
	{
		get
		{
			return _minValidPercent;
		}
		set
		{
			if (!(value >= 0.0) || !(value <= 1.0))
			{
				throw new ArgumentOutOfRangeException();
			}
			_minValidPercent = value;
		}
	}

	private int ExpandedSize
	{
		get
		{
			checked
			{
				if (_currentSize < 1024)
				{
					return 2 * _currentSize;
				}
				if (_currentSize < 10240)
				{
					return _currentSize + 1024;
				}
				return 10240;
			}
		}
	}

	public Vertex2F[] Points => ArrayHelper.ArrayCopy(_v, 0, _pointsCount);

	public Line CurrentLine => new Line(_currentLine);

	public LinearRegressionAlgo(double minValidPercent, double WelschCoeff)
	{
		_windowSize = double.NaN;
		MinValidPercent = minValidPercent;
		_WelschCoeff = WelschCoeff;
		_x = new double[128];
		_y = new double[128];
		_v = new Vertex2F[128];
		_valid = new bool[128];
		_currentSize = 128;
		_isEmpty = true;
		_isWrapping = false;
	}

	private static bool ValidateWindowSize(double val)
	{
		return DoubleHelper.IsPositive(val);
	}

	public double Next(double windowSize, double x, double y)
	{
		if (_windowSize != windowSize && !ValidateWindowSize(windowSize))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_isEmpty)
		{
			Add(x, y);
			return double.NaN;
		}
		checked
		{
			int idx2;
			if (windowSize <= _windowSize)
			{
				if (LocateNewStartFw(x - windowSize, out var idx))
				{
					_validCount -= CalcValidCount(_startPos, idx);
					_startPos = idx;
				}
				else
				{
					Reset(keepHistory: true);
				}
			}
			else if (LocateNewStartBw(x - windowSize, out idx2))
			{
				_validCount += CalcValidCount(idx2, _startPos);
				_startPos = idx2;
			}
			if (!_isEmpty && _startPos == _pos && !ExpandStorage())
			{
				WipeLast();
			}
			_windowSize = windowSize;
			bool flag = Add(x, y);
			int num = _pos - _startPos;
			if (num <= 0)
			{
				num += _currentSize;
			}
			int val = (int)Math.Floor((double)num * _minValidPercent);
			if (_validCount < Math.Max(val, 10))
			{
				return double.NaN;
			}
			if (flag && FitLine.Calculate(count: _pointsCount = GeneratePoints(), points: _v, dist: DistanceType.WELSCH, param: _WelschCoeff, reps: 0.01, aeps: 0.01, line: out var line))
			{
				_currentLine = line;
				_currentLineX = _x[_startPos];
			}
			if (_currentLine != null)
			{
				Vertex2F direction = _currentLine.Direction;
				Vertex2F point = _currentLine.Point;
				double num2 = x - _currentLineX - 0.5 * windowSize - point.X;
				return direction.Y * num2 / direction.X + point.Y;
			}
			return double.NaN;
		}
	}

	private void WrapInc(ref int idx)
	{
		checked
		{
			idx++;
			if (idx == _currentSize)
			{
				idx = 0;
				_isWrapping = true;
			}
		}
	}

	private bool Add(double x, double y)
	{
		bool flag = DoubleHelper.IsNumber(y);
		_x[_pos] = x;
		_y[_pos] = y;
		_valid[_pos] = flag;
		WrapInc(ref _pos);
		checked
		{
			if (flag)
			{
				_validCount++;
			}
			_isEmpty = false;
			return flag;
		}
	}

	private bool LocateNewStartFw(double x, out int idx)
	{
		if (_startPos >= _pos)
		{
			int num = checked(_currentSize - 1);
			if (_x[num] >= x)
			{
				return Search(_startPos, _currentSize, x, out idx);
			}
			if (_pos > 0)
			{
				return Search(0, _pos, x, out idx);
			}
			idx = -1;
			return false;
		}
		return Search(_startPos, _pos, x, out idx);
	}

	private bool LocateNewStartBw(double x, out int idx)
	{
		idx = -1;
		if (_isWrapping)
		{
			if (_startPos > _pos)
			{
				return Search(_pos, _startPos, x, out idx);
			}
			if (_startPos < _pos)
			{
				int num = checked(_currentSize - 1);
				if (_x[num] >= x)
				{
					return Search(_pos, _currentSize, x, out idx);
				}
				if (_startPos <= 0)
				{
					return false;
				}
				return Search(0, _startPos, x, out idx);
			}
			return false;
		}
		if (_startPos <= 0)
		{
			return false;
		}
		return Search(0, _startPos, x, out idx);
	}

	private bool Search(int from, int to, double target, out int idx)
	{
		int num = from;
		checked
		{
			int num2 = Math.Min(to, from + 3);
			for (int i = num; i < num2; i++)
			{
				if (_x[i] >= target)
				{
					idx = i;
					return true;
				}
			}
			num = num2;
			num2 = to - 1;
			if (num > num2)
			{
				idx = -1;
				return false;
			}
			while (num < num2)
			{
				int i = num + (num2 - num >> 1);
				if (_x[i] >= target)
				{
					num2 = i;
				}
				else
				{
					num = i + 1;
				}
			}
			idx = num;
			return _x[idx] >= target;
		}
	}

	private int CalcValidCount(int from, int to)
	{
		bool flag = from > to;
		int num = (flag ? _currentSize : to);
		int num2 = 0;
		checked
		{
			for (int i = from; i < num; i++)
			{
				if (_valid[i])
				{
					num2++;
				}
			}
			if (flag)
			{
				for (int j = 0; j < to; j++)
				{
					if (_valid[j])
					{
						num2++;
					}
				}
			}
			return num2;
		}
	}

	private bool ExpandStorage()
	{
		int expandedSize = ExpandedSize;
		if (_currentSize >= expandedSize)
		{
			return false;
		}
		double[] array = new double[expandedSize];
		double[] array2 = new double[expandedSize];
		Vertex2F[] v = new Vertex2F[expandedSize];
		bool[] array3 = new bool[expandedSize];
		int num = checked(_currentSize - _startPos);
		Array.Copy(_x, _startPos, array, 0, num);
		Array.Copy(_x, 0, array, num, _startPos);
		Array.Copy(_y, _startPos, array2, 0, num);
		Array.Copy(_y, 0, array2, num, _startPos);
		Array.Copy(_valid, _startPos, array3, 0, num);
		Array.Copy(_valid, 0, array3, num, _startPos);
		_startPos = 0;
		_pos = _currentSize;
		_currentSize = expandedSize;
		_isWrapping = false;
		_x = array;
		_y = array2;
		_v = v;
		_valid = array3;
		return true;
	}

	private void WipeLast()
	{
		WrapInc(ref _startPos);
		checked
		{
			if (_valid[_pos])
			{
				_validCount--;
			}
		}
	}

	private int GeneratePoints()
	{
		double num = _x[_startPos];
		bool flag = _pos <= _startPos;
		int num2 = (flag ? _currentSize : _pos);
		int num3 = 0;
		checked
		{
			for (int i = _startPos; i < num2; i++)
			{
				if (_valid[i])
				{
					_v[num3] = new Vertex2F(_x[i] - num, _y[i]);
					num3++;
				}
			}
			if (flag)
			{
				for (int j = 0; j < _pos; j++)
				{
					if (_valid[j])
					{
						_v[num3] = new Vertex2F(_x[j] - num, _y[j]);
						num3++;
					}
				}
			}
			return num3;
		}
	}

	public void Reset()
	{
		Reset(keepHistory: false);
	}

	private void Reset(bool keepHistory)
	{
		if (keepHistory)
		{
			_startPos = _pos;
		}
		else
		{
			_startPos = 0;
			_pos = 0;
			_isWrapping = false;
		}
		_validCount = 0;
		_isEmpty = true;
		_currentLine = null;
		_windowSize = double.NaN;
	}
}
