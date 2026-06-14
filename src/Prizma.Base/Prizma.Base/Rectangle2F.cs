using System;

namespace Prizma.Base;

public struct Rectangle2F
{
	public readonly double X;

	public readonly double Y;

	public readonly double Width;

	public readonly double Height;

	public Vertex2F MinVertex => new Vertex2F(X, Y);

	public Vertex2F MinXVertex => new Vertex2F(X, Y + Height);

	public Vertex2F MaxVertex => new Vertex2F(X + Width, Y + Height);

	public Vertex2F MinYVertex => new Vertex2F(X + Width, Y);

	public Vertex2F Center => new Vertex2F(X + 0.5 * Width, Y + 0.5 * Height);

	public bool IsValid
	{
		get
		{
			if (MinVertex.IsValid)
			{
				return MaxVertex.IsValid;
			}
			return false;
		}
	}

	public Rectangle2F(double x, double y, double width, double height)
	{
		if (width >= 0.0)
		{
			X = x;
			Width = width;
		}
		else
		{
			X = x + width;
			Width = 0.0 - width;
		}
		if (height >= 0.0)
		{
			Y = y;
			Height = height;
		}
		else
		{
			Y = y + height;
			Height = 0.0 - height;
		}
	}

	public Rectangle2F(Vertex2F point1, Vertex2F point2)
	{
		X = Math.Min(point1.X, point2.X);
		Y = Math.Min(point1.Y, point2.Y);
		Width = Math.Max(Math.Max(point1.X, point2.X) - X, 0.0);
		Height = Math.Max(Math.Max(point1.Y, point2.Y) - Y, 0.0);
	}

	public bool Contains(Vertex2F point)
	{
		if (point.X >= X && point.X <= X + Width && point.Y >= Y && point.Y <= Y + Height)
		{
			return true;
		}
		return false;
	}

	public Rectangle2F ResizeBy(double percent, Vertex2F location)
	{
		return new Rectangle2F(X + percent * (location.X - X), Y + percent * (location.Y - Y), Width * (1.0 - percent), Height * (1.0 - percent));
	}

	public static Rectangle2F FromMinBoundingRectangle(Vertex2F[] input)
	{
		if (input == null || input.Length == 0)
		{
			throw new ArgumentException("input");
		}
		double x;
		double num = (x = input[0].X);
		double y;
		double num2 = (y = input[0].Y);
		int num3 = input.Length;
		for (int i = 1; i < num3; i = checked(i + 1))
		{
			if (input[i].X > num)
			{
				num = input[i].X;
			}
			if (input[i].X < x)
			{
				x = input[i].X;
			}
			if (input[i].Y > num2)
			{
				num2 = input[i].Y;
			}
			if (input[i].Y < y)
			{
				y = input[i].Y;
			}
		}
		return new Rectangle2F(x, y, num - x, num2 - y);
	}
}
