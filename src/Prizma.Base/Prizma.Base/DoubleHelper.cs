using System;

namespace Prizma.Base;

public static class DoubleHelper
{
	private static readonly double _maxDecimal;

	private static readonly double _minDecimal;

	private static readonly double _maxInt;

	private static readonly double _minInt;

	static DoubleHelper()
	{
		_maxDecimal = Math.Pow(2.0, 96.0);
		_minDecimal = 0.0 - _maxDecimal;
		_maxInt = 2147483648.0;
		_minInt = -2147483649.0;
	}

	public static bool IsNumber(double value)
	{
		if (value >= double.MinValue)
		{
			return value <= double.MaxValue;
		}
		return false;
	}

	public static bool IsPositive(double value)
	{
		if (value > 0.0)
		{
			return value <= double.MaxValue;
		}
		return false;
	}

	public static bool IsPositiveOrZero(double value)
	{
		if (value >= 0.0)
		{
			return value <= double.MaxValue;
		}
		return false;
	}

	public static bool IsNegative(double value)
	{
		if (value < 0.0)
		{
			return value >= double.MinValue;
		}
		return false;
	}

	public static bool IsNegativeOrZero(double value)
	{
		if (value <= 0.0)
		{
			return value >= double.MinValue;
		}
		return false;
	}

	public static bool EqualsWithPrecision2(double value1, double value2)
	{
		return EqualsWithPrecision(value1, value2, 0.009999999776482582);
	}

	public static bool EqualsWithPrecision3(double value1, double value2)
	{
		return EqualsWithPrecision(value1, value2, 0.0010000000474974513);
	}

	public static bool EqualsWithPrecision4(double value1, double value2)
	{
		return EqualsWithPrecision(value1, value2, 9.999999747378752E-05);
	}

	public static bool EqualsWithPrecision5(double value1, double value2)
	{
		return EqualsWithPrecision(value1, value2, 9.999999747378752E-06);
	}

	public static bool EqualsWithPrecision(double value1, double value2, double precision)
	{
		return Math.Abs(value1 - value2) < precision;
	}

	public static bool TryConvertToDecimal(double value, out decimal decimalValue)
	{
		if (value > _minDecimal && value < _maxDecimal)
		{
			decimalValue = (decimal)value;
			return true;
		}
		decimalValue = default(decimal);
		return false;
	}

	public static bool TryTruncateToInt32(double value, ref int intValue)
	{
		if (value > _minInt && value < _maxInt)
		{
			intValue = checked((int)value);
			return true;
		}
		return false;
	}
}
