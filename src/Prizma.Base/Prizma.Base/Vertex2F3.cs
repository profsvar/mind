using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit)]
public struct Vertex2F3 : IEquatable<Vertex2F3>, IComparable<Vertex2F3>
{
	[FieldOffset(0)]
	public readonly double X;

	[FieldOffset(8)]
	public readonly double Y;

	[FieldOffset(16)]
	public readonly double Z;

	public bool IsValid
	{
		get
		{
			if (DoubleHelper.IsNumber(X) && DoubleHelper.IsNumber(Y))
			{
				return DoubleHelper.IsNumber(Z);
			}
			return false;
		}
	}

	public Vertex2F3(double x, double y, double z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public Vertex2F3 Add(Vertex2F3 v)
	{
		return new Vertex2F3(X + v.X, Y + v.Y, Z + v.Z);
	}

	public Vertex2F3 Sub(Vertex2F3 v)
	{
		return new Vertex2F3(X - v.X, Y - v.Y, Z - v.Z);
	}

	public double Distance2To(Vertex2F3 other)
	{
		double num = X - other.X;
		double num2 = Y - other.Y;
		double num3 = Z - other.Z;
		return num * num + num2 * num2 + num3 * num3;
	}

	public double Distance2To(double x, double y, double z)
	{
		double num = X - x;
		double num2 = Y - y;
		double num3 = Z - z;
		return num * num + num2 * num2 + num3 * num3;
	}

	public static explicit operator Vertex2F(Vertex2F3 v)
	{
		return new Vertex2F(v.X, v.Y);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Vertex2F3 vertex2F))
		{
			return false;
		}
		if (vertex2F.X == X && vertex2F.Y == Y)
		{
			return vertex2F.Z == Z;
		}
		return false;
	}

	public bool Equals(Vertex2F3 other)
	{
		if (X == other.X && Y == other.Y)
		{
			return Z == other.Z;
		}
		return false;
	}

	public override int GetHashCode()
	{
		double x = X;
		int hashCode = x.GetHashCode();
		x = Y;
		int num = hashCode ^ x.GetHashCode();
		x = Z;
		return num ^ x.GetHashCode();
	}

	public int CompareTo(Vertex2F3 vertex)
	{
		double z;
		if (X == vertex.X)
		{
			if (Y == vertex.Y)
			{
				z = Z;
				return z.CompareTo(vertex.Z);
			}
			z = Y;
			return z.CompareTo(vertex.Y);
		}
		z = X;
		return z.CompareTo(vertex.X);
	}

	public override string ToString()
	{
		return $"({X},{Y},{Z})";
	}

	public static int CompareByX(Vertex2F3 a, Vertex2F3 b)
	{
		double x = a.X;
		return x.CompareTo(b.X);
	}

	public static int CompareByY(Vertex2F3 a, Vertex2F3 b)
	{
		double y = a.Y;
		return y.CompareTo(b.Y);
	}

	public static int CompareByZ(Vertex2F3 a, Vertex2F3 b)
	{
		double z = a.Z;
		return z.CompareTo(b.Z);
	}
}
