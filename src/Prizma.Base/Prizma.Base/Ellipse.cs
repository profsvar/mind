using System;

namespace Prizma.Base;

public class Ellipse
{
	public readonly Vertex2F Center;

	public readonly Vertex2F AxisA;

	public readonly double A;

	public readonly double B;

	public double X => Center.X;

	public double Y => Center.Y;

	public bool IsValid
	{
		get
		{
			if (Center.IsValid && DoubleHelper.IsPositive(A) && DoubleHelper.IsPositive(B) && AxisA.IsValid)
			{
				if (AxisA.X == 0.0)
				{
					return AxisA.Y != 0.0;
				}
				return true;
			}
			return false;
		}
	}

	public Ellipse(Vertex2F center, Vertex2F axisA, double a, double b)
	{
		Center = center;
		if (a >= b)
		{
			AxisA = axisA;
			A = a;
			B = b;
		}
		else
		{
			AxisA = new Vertex2F(0.0 - axisA.Y, axisA.X);
			A = b;
			B = a;
		}
	}

	public Ellipse(double[] coefficients)
	{
		if (coefficients == null)
		{
			throw new ArgumentNullException();
		}
		if (coefficients.Length != 6)
		{
			throw new ArgumentOutOfRangeException();
		}
		double num = coefficients[0];
		double num2 = coefficients[1];
		double num3 = coefficients[2];
		double num4 = coefficients[3];
		double num5 = coefficients[4];
		double num6 = coefficients[5];
		double num7 = 1.0 / (num2 * num2 - 4.0 * num * num3);
		double x = (2.0 * num3 * num4 - num2 * num5) * num7;
		double y = (2.0 * num * num5 - num2 * num4) * num7;
		Center = new Vertex2F(x, y);
		double num8 = Math.Sqrt((num - num3) * (num - num3) + num2 * num2);
		double num9 = 2.0 * ((num2 * num4 * num5 - num * num5 * num5 - num3 * num4 * num4) * num7 - num6);
		double num10 = num + num3;
		A = Math.Sqrt(num9 / (num10 - num8));
		B = Math.Sqrt(num9 / (num10 + num8));
		if (num10 < 0.0)
		{
			double a = A;
			A = B;
			B = a;
		}
		double num11 = ((num2 != 0.0) ? (0.5 * Math.Atan(num2 / (num - num3))) : 0.0);
		if (Math.Abs(num) > Math.Abs(num3))
		{
			num11 += Math.PI / 2.0;
		}
		AxisA = new Vertex2F(Math.Cos(num11), Math.Sin(num11));
	}
}
