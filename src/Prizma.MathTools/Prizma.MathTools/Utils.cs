using System;

namespace Prizma.MathTools;

public static class Utils
{
	public static int Mod(int x, int m)
	{
		int num = x % m;
		if (num >= 0)
		{
			return num;
		}
		return checked(num + m);
	}

	public static decimal Sqrt(decimal x)
	{
		if (x < 0m)
		{
			throw new ArithmeticException();
		}
		decimal num = (decimal)Math.Sqrt((double)x);
		decimal num2;
		do
		{
			num2 = num;
			if (num2 == 0.0m)
			{
				return 0m;
			}
			num = (num2 + x / num2) / 2m;
		}
		while (num2 != num);
		return num;
	}

	public static int Clamp(int value, int min, int max)
	{
		if (min > max)
		{
			throw new ArgumentException();
		}
		if (value >= min)
		{
			if (value <= max)
			{
				return value;
			}
			return max;
		}
		return min;
	}

	public static double Clamp(double value, double min, double max)
	{
		if (min > max)
		{
			throw new ArgumentException();
		}
		if (!(value < min))
		{
			if (!(value > max))
			{
				return value;
			}
			return max;
		}
		return min;
	}

	public static bool LongAdd(long a, long b, out long sum)
	{
		checked
		{
			if (a >= 0)
			{
				if (b <= long.MaxValue - a)
				{
					goto IL_0023;
				}
			}
			else if (b >= long.MinValue - a)
			{
				goto IL_0023;
			}
			sum = 0L;
			return false;
		}
		IL_0023:
		sum = checked(a + b);
		return true;
	}

	public static bool LongSub(long a, long b, out long diff)
	{
		checked
		{
			if (a >= 0)
			{
				if (b >= a - long.MaxValue)
				{
					goto IL_0023;
				}
			}
			else if (b <= a - long.MinValue)
			{
				goto IL_0023;
			}
			diff = 0L;
			return false;
		}
		IL_0023:
		diff = checked(a - b);
		return true;
	}

	public static long GreatestCommonDivisor(long a, long b)
	{
		if (a < 0 || b < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		while (b != 0L)
		{
			long num = b;
			b = a % b;
			a = num;
		}
		return a;
	}
}
