using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit)]
public struct Vertex2F : IEquatable<Vertex2F>, IComparable<Vertex2F>
{
	public static readonly Vertex2F Invalid = new Vertex2F(double.NaN, double.NaN);

	public static readonly Vertex2F Zero = new Vertex2F(0.0, 0.0);

	public static readonly Vertex2F UnitX = new Vertex2F(1.0, 0.0);

	public static readonly Vertex2F UnitY = new Vertex2F(0.0, 1.0);

	[FieldOffset(0)]
	public readonly double X;

	[FieldOffset(8)]
	public readonly double Y;

	public bool IsValid
	{
		get
		{
			if (DoubleHelper.IsNumber(X))
			{
				return DoubleHelper.IsNumber(Y);
			}
			return false;
		}
	}

	public VertexF ToVertexF => new VertexF(X, Y);

	public double Distance2ToZero => X * X + Y * Y;

	public double DistanceToZero => Math.Sqrt(Distance2ToZero);

	public Vertex2F(double x, double y)
	{
		X = x;
		Y = y;
	}

	public Vertex2F(VertexF v)
		: this(v.X, v.Y)
	{
	}

	public Vertex2F3 WithZ(double z)
	{
		return new Vertex2F3(X, Y, z);
	}

	public Vertex2F Add(Vertex2F v)
	{
		return new Vertex2F(X + v.X, Y + v.Y);
	}

	public Vertex2F Sub(Vertex2F v)
	{
		return new Vertex2F(X - v.X, Y - v.Y);
	}

	public Vertex2F Negate()
	{
		return new Vertex2F(0.0 - X, 0.0 - Y);
	}

	public Vertex2F Scale(double factor)
	{
		return new Vertex2F(X * factor, Y * factor);
	}

	public double Distance2To(Vertex2F other)
	{
		double num = X - other.X;
		double num2 = Y - other.Y;
		return num * num + num2 * num2;
	}

	public double Distance2To(double x1, double y1)
	{
		double num = X - x1;
		double num2 = Y - y1;
		return num * num + num2 * num2;
	}

	public double DotProduct(Vertex2F v)
	{
		return X * v.X + Y * v.Y;
	}

	public double CrossProduct(Vertex2F v)
	{
		return X * v.Y - Y * v.X;
	}

	public Vertex2F Normalize()
	{
		double num = 1.0 / DistanceToZero;
		return new Vertex2F(X * num, Y * num);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Vertex2F vertex2F))
		{
			return false;
		}
		if (vertex2F.X == X)
		{
			return vertex2F.Y == Y;
		}
		return false;
	}

	public bool Equals(Vertex2F other)
	{
		if (X == other.X)
		{
			return Y == other.Y;
		}
		return false;
	}

	public override int GetHashCode()
	{
		double x = X;
		int hashCode = x.GetHashCode();
		x = Y;
		return hashCode ^ x.GetHashCode();
	}

	public int CompareTo(Vertex2F vertex)
	{
		double y;
		if (X == vertex.X)
		{
			y = Y;
			return y.CompareTo(vertex.Y);
		}
		y = X;
		return y.CompareTo(vertex.X);
	}

	public override string ToString()
	{
		return $"({X},{Y})";
	}

	public static int CompareByX(Vertex2F a, Vertex2F b)
	{
		double x = a.X;
		return x.CompareTo(b.X);
	}

	public static int CompareByY(Vertex2F a, Vertex2F b)
	{
		double y = a.Y;
		return y.CompareTo(b.Y);
	}
}
