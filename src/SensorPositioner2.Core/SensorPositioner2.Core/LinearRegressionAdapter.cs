using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class LinearRegressionAdapter
{
	private enum Mode
	{
		Moving,
		Staying
	}

	private readonly double _WelschCoeff;

	private LinearRegressionAlgo _algo;

	private bool _useAlgo;

	private bool _updateAlgo;

	private double _minValidPercent;

	private int _autoDisableDelay;

	private TimeSpan _lastTimestamp;

	private double _lastX;

	private double _lastY;

	private Mode _mode;

	public bool UseAlgo
	{
		get
		{
			return _useAlgo;
		}
		set
		{
			if (!value)
			{
				_algo = null;
			}
			_useAlgo = value;
		}
	}

	public double MinValidPercent
	{
		get
		{
			return _minValidPercent;
		}
		set
		{
			if (_algo != null)
			{
				_algo.MinValidPercent = value;
			}
			_minValidPercent = value;
		}
	}

	public int AutoDisableDelay
	{
		get
		{
			return _autoDisableDelay;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			_autoDisableDelay = value;
		}
	}

	public LinearRegressionAdapter(double WelschCoeff)
	{
		_WelschCoeff = WelschCoeff;
		UpdateState(double.NaN, TimeSpan.MinValue);
	}

	public double Process(double windowSize, double x, double y, TimeSpan timestamp)
	{
		double num;
		if (_useAlgo)
		{
			if (_updateAlgo || _algo == null)
			{
				_algo = new LinearRegressionAlgo(_minValidPercent, _WelschCoeff);
				UpdateState(double.NaN, TimeSpan.MinValue);
				_updateAlgo = false;
			}
			if (!DoubleHelper.IsNumber(x) || timestamp < _lastTimestamp)
			{
				_algo.Reset();
				UpdateState(double.NaN, timestamp);
				return double.NaN;
			}
			if (x < _lastX)
			{
				_algo.Reset();
			}
			else
			{
				if (x == _lastX)
				{
					if (_mode == Mode.Staying && _autoDisableDelay != 0)
					{
						return y;
					}
					if (_autoDisableDelay == 0 || (timestamp - _lastTimestamp).TotalMilliseconds < (double)_autoDisableDelay)
					{
						return _lastY;
					}
					_mode = Mode.Staying;
					return y;
				}
				if (_mode == Mode.Staying)
				{
					_algo.Reset();
				}
			}
			num = _algo.Next(windowSize, x, y);
			UpdateState(x, timestamp);
			_lastY = num;
		}
		else
		{
			num = y;
			_algo = null;
		}
		return num;
	}

	private void UpdateState(double x, TimeSpan timestamp)
	{
		_lastX = x;
		_lastTimestamp = timestamp;
		_mode = Mode.Moving;
	}

	public void UpdateAlgo()
	{
		_updateAlgo = true;
	}
}
