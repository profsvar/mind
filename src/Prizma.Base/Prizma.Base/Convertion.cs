using System;
using System.Globalization;

namespace Prizma.Base;

public static class Convertion
{
	private static NumberStyles _floatPointNumberStyle = NumberStyles.Integer | NumberStyles.AllowDecimalPoint;

	private static NumberFormatInfo _numberFormatInfoInvariant = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();

	public static string Decimal2String(decimal value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	public static string Decimal2String(decimal value, int digit)
	{
		if (digit < 0)
		{
			digit = 0;
		}
		else if (digit > 99)
		{
			digit = 99;
		}
		_numberFormatInfoInvariant.NumberDecimalDigits = digit;
		return value.ToString("F", _numberFormatInfoInvariant);
	}

	public static string Decimal2StringCompact(decimal value, int maxDigits)
	{
		if (maxDigits < 0)
		{
			maxDigits = 0;
		}
		else if (maxDigits > 28)
		{
			maxDigits = 28;
		}
		return Math.Round(value, maxDigits, MidpointRounding.AwayFromZero).ToString("0.############################", _numberFormatInfoInvariant);
	}

	public static bool String2Decimal(string value, out decimal outValue)
	{
		return decimal.TryParse(value, _floatPointNumberStyle, CultureInfo.InvariantCulture, out outValue);
	}

	public static string Double2String(double value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	public static string Double2String(double value, int digit)
	{
		if (digit < 0)
		{
			digit = 0;
		}
		else if (digit > 99)
		{
			digit = 99;
		}
		_numberFormatInfoInvariant.NumberDecimalDigits = digit;
		return value.ToString("F", _numberFormatInfoInvariant);
	}

	public static bool String2Double(string value, out double outValue)
	{
		return double.TryParse(value, _floatPointNumberStyle, CultureInfo.InvariantCulture, out outValue);
	}

	public static string Date2String(DateTime date)
	{
		return date.ToString(DateTimeFormatInfo.InvariantInfo.ShortDatePattern, CultureInfo.InvariantCulture);
	}

	public static bool String2Date(string value, out DateTime date)
	{
		return DateTime.TryParseExact(value, DateTimeFormatInfo.InvariantInfo.ShortDatePattern, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
	}
}
