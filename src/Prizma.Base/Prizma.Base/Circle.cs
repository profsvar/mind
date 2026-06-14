using System;

namespace Prizma.Base;

public class Circle
{
	public readonly Vertex2F Center;

	public readonly double R;

	public double X => Center.X;

	public double Y => Center.Y;

	public double Diameter => R + R;

	public bool IsValid
	{
		get
		{
			if (Center.IsValid)
			{
				return DoubleHelper.IsPositiveOrZero(R);
			}
			return false;
		}
	}

	public Circle(double x, double y, double r)
	{
		Center = new Vertex2F(x, y);
		R = r;
	}

	public Circle(Vertex2F center, double r)
	{
		Center = center;
		R = r;
	}

	public Circle(Circle otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Center = otherInstance.Center;
		R = otherInstance.R;
	}
}
