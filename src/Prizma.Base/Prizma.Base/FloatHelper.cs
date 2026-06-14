namespace Prizma.Base;

public static class FloatHelper
{
	public static bool IsNumber(float value)
	{
		if (value >= float.MinValue)
		{
			return value <= float.MaxValue;
		}
		return false;
	}

	public static bool IsPositive(float value)
	{
		if (value > 0f)
		{
			return value <= float.MaxValue;
		}
		return false;
	}

	public static bool IsPositiveOrZero(float value)
	{
		if (value >= 0f)
		{
			return value <= float.MaxValue;
		}
		return false;
	}

	public static bool IsNegative(float value)
	{
		if (value < 0f)
		{
			return value >= float.MinValue;
		}
		return false;
	}

	public static bool IsNegativeOrZero(float value)
	{
		if (value <= 0f)
		{
			return value >= float.MinValue;
		}
		return false;
	}
}
