using System;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

public sealed class DoubleMapping
{
	private readonly double _min;

	private readonly double _max;

	private readonly double _invalid;

	public static DoubleMapping Range099 { get; } = new DoubleMapping(0.0, 0.99);


	public static DoubleMapping ZeroOne { get; } = new DoubleMapping(0.0, 1.0);


	public static DoubleMapping Range10Type1 { get; } = new DoubleMapping(1.0, 10.0);


	public static DoubleMapping Angle899 { get; } = new DoubleMapping(0.0, 89.9);


	public static DoubleMapping Range90 { get; } = new DoubleMapping(0.0, 90.0);


	public static DoubleMapping Range180 { get; } = new DoubleMapping(0.0, 180.0);


	public static DoubleMapping Range1k { get; } = new DoubleMapping(0.0, 1000.0);


	public static DoubleMapping Range1kType1 { get; } = new DoubleMapping(0.1, 1000.0);


	public static DoubleMapping Range1kType2 { get; } = new DoubleMapping(0.01, 1000.0);


	public static DoubleMapping Range10k { get; } = new DoubleMapping(0.0, 10000.0);


	public static DoubleMapping Range10kType1 { get; } = new DoubleMapping(-10000.0, 10000.0);


	public static DoubleMapping Range10kType2 { get; } = new DoubleMapping(0.01, 10000.0);


	public decimal Minimum { get; set; }

	public decimal Maximum { get; set; }

	public DoubleMapping(double min, double max)
		: this(min, max, (min <= 0.0 && max >= 0.0) ? 0.0 : min)
	{
	}

	public DoubleMapping(double min, double max, double invalid)
	{
		if (!DoubleHelper.TryConvertToDecimal(min, out var decimalValue) || !DoubleHelper.TryConvertToDecimal(max, out var decimalValue2))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (decimalValue > decimalValue2)
		{
			throw new ArgumentException();
		}
		if (!(invalid >= min) || !(invalid <= max))
		{
			throw new ArgumentOutOfRangeException();
		}
		_min = min;
		_max = max;
		_invalid = invalid;
		Minimum = decimalValue;
		Maximum = decimalValue2;
	}

	public decimal Convert(double? val)
	{
		if (!val.HasValue || !DoubleHelper.IsNumber(val.Value))
		{
			val = _invalid;
		}
		else if (!(val >= _min) || !(val <= _max))
		{
			throw new ArgumentOutOfRangeException();
		}
		decimal num = (decimal)val.Value;
		if (!(num < Minimum))
		{
			if (!(num > Maximum))
			{
				return num;
			}
			return Maximum;
		}
		return Minimum;
	}

	public double Convert(decimal? val)
	{
		if (!val.HasValue)
		{
			return _invalid;
		}
		decimal? num = val;
		decimal minimum = Minimum;
		if ((num.GetValueOrDefault() >= minimum) & num.HasValue)
		{
			num = val;
			minimum = Maximum;
			if ((num.GetValueOrDefault() <= minimum) & num.HasValue)
			{
				double num2 = (double)val.Value;
				if (!(num2 < _min))
				{
					if (!(num2 > _max))
					{
						return num2;
					}
					return _max;
				}
				return _min;
			}
		}
		throw new ArgumentOutOfRangeException();
	}
}
