using System;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public class LS2DSensorCalibrationTable
{
	public int Width { get; }

	public int Height { get; }

	public Vertex2F[] Table { get; }

	public LS2DSensorCalibrationTable(int width, int height, Vertex2F[] table = null)
	{
		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		Width = width;
		Height = height;
		checked
		{
			if (table == null)
			{
				Table = new Vertex2F[width * height];
				return;
			}
			if (table.Length != width * height)
			{
				throw new ArgumentException();
			}
			Table = table;
		}
	}

	public Vertex2F GetPoint(int x, int y)
	{
		if (x < 0 || x >= Width || y < 0 || y >= Height)
		{
			return Vertex2F.Invalid;
		}
		return getPoint(x, y);
	}

	public Vertex2F GetPoint(int idx)
	{
		if (idx < 0 || idx >= Table.Length)
		{
			return Vertex2F.Invalid;
		}
		return Table[idx];
	}

	private Vertex2F getPoint(int x, int y)
	{
		return Table[checked(y * Width + x)];
	}

	public Vertex2F GetPoint(Vertex2F pixel)
	{
		if (checked(!(pixel.X >= 0.0) || !(pixel.X <= (double)(Width - 1)) || !(pixel.Y >= 0.0) || !(pixel.Y <= (double)(Height - 1))))
		{
			return Vertex2F.Invalid;
		}
		return getBilinearInterpolated(pixel);
	}

	private Vertex2F getBilinearInterpolated(Vertex2F p)
	{
		checked
		{
			int num = (int)p.X;
			int num2 = (int)p.Y;
			double num3 = p.X - (double)num;
			double num4 = p.Y - (double)num2;
			Vertex2F point2;
			Vertex2F point;
			if (num4 == 0.0)
			{
				if (num3 == 0.0)
				{
					return getPoint(num, num2);
				}
				point = getPoint(num, num2);
				point2 = getPoint(num + 1, num2);
				return point.Scale(1.0 - num3).Add(point2.Scale(num3));
			}
			Vertex2F point3;
			if (num3 == 0.0)
			{
				point = getPoint(num, num2);
				point3 = getPoint(num, num2 + 1);
				return point.Scale(1.0 - num4).Add(point3.Scale(num4));
			}
			point = getPoint(num, num2);
			point2 = getPoint(num + 1, num2);
			point3 = getPoint(num, num2 + 1);
			Vertex2F point4 = getPoint(num + 1, num2 + 1);
			point = point.Scale(1.0 - num3).Add(point2.Scale(num3));
			point3 = point3.Scale(1.0 - num3).Add(point4.Scale(num3));
			return point.Scale(1.0 - num4).Add(point3.Scale(num4));
		}
	}
}
