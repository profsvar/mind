using System;

namespace SensorPositioner2.AvaloniaUI;

public sealed class IntegerMapping
{
	private int _min;

	private int _max;

	private int _invalid;

	public static IntegerMapping Range12 { get; } = new IntegerMapping(0, 12);


	public static IntegerMapping Range12Type1 { get; } = new IntegerMapping(1, 12);


	public static IntegerMapping Range100Type1 { get; } = new IntegerMapping(1, 100);


	public static IntegerMapping Range511 { get; } = new IntegerMapping(0, 511);


	public static IntegerMapping Range512 { get; } = new IntegerMapping(0, 512);


	public static IntegerMapping Range1k { get; } = new IntegerMapping(0, 1000);


	public static IntegerMapping Range1023 { get; } = new IntegerMapping(0, 1023);


	public static IntegerMapping Range1023Type1 { get; } = new IntegerMapping(1, 1023);


	public static IntegerMapping Range1024 { get; } = new IntegerMapping(0, 1024);


	public static IntegerMapping Range1024Type1 { get; } = new IntegerMapping(1, 1024);


	public static IntegerMapping Range1024Type2 { get; } = new IntegerMapping(2, 1024);


	public static IntegerMapping Range1024Type3 { get; } = new IntegerMapping(3, 1024);


	public static IntegerMapping Range1264 { get; } = new IntegerMapping(0, 1264);


	public static IntegerMapping Range1280Type1 { get; } = new IntegerMapping(16, 1280);


	public static IntegerMapping Range60k { get; } = new IntegerMapping(0, 60000);


	public static IntegerMapping Range65k { get; } = new IntegerMapping(0, 65000);


	public decimal Minimum { get; set; }

	public decimal Maximum { get; set; }

	public IntegerMapping(int min, int max)
		: this(min, max, (min > 0 || max < 0) ? min : 0)
	{
	}

	public IntegerMapping(int min, int max, int invalid)
	{
		if (min > max)
		{
			throw new ArgumentException();
		}
		if (invalid < min || invalid > max)
		{
			throw new ArgumentOutOfRangeException();
		}
		_min = min;
		_max = max;
		_invalid = invalid;
		Minimum = min;
		Maximum = max;
	}

	public decimal Convert(int? val)
	{
		if (!val.HasValue)
		{
			return _invalid;
		}
		if (!(val >= _min) || !(val <= _max))
		{
			throw new ArgumentOutOfRangeException();
		}
		return val.Value;
	}

	public int Convert(decimal? val)
	{
		if (!val.HasValue)
		{
			return _invalid;
		}
		int num = (int)val.Value;
		if (num >= _min)
		{
			if (num <= _max)
			{
				return num;
			}
			return _max;
		}
		return _min;
	}
}
