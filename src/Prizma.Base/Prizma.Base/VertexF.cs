using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit)]
public struct VertexF : IEquatable<VertexF>, IComparable<VertexF>
{
	public static readonly VertexF Invalid = new VertexF(float.NaN, float.NaN);

	[FieldOffset(0)]
	public readonly float X;

	[FieldOffset(4)]
	public readonly float Y;

	public bool IsValid
	{
		get
		{
			if (FloatHelper.IsNumber(X))
			{
				return FloatHelper.IsNumber(Y);
			}
			return false;
		}
	}

	public VertexF(float x, float y)
	{
		X = x;
		Y = y;
	}

	public VertexF(double x, double y)
	{
		X = (float)x;
		Y = (float)y;
	}

	public double Distance2To(VertexF other)
	{
		double num = (double)X - (double)other.X;
		double num2 = (double)Y - (double)other.Y;
		return num * num + num2 * num2;
	}

	public double Distance2To(double x1, double y1)
	{
		double num = x1 - (double)X;
		double num2 = y1 - (double)Y;
		return num * num + num2 * num2;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is VertexF vertexF))
		{
			return false;
		}
		if (vertexF.X == X)
		{
			return vertexF.Y == Y;
		}
		return false;
	}

	public bool Equals(VertexF other)
	{
		if (X == other.X)
		{
			return Y == other.Y;
		}
		return false;
	}

	public override int GetHashCode()
	{
		float x = X;
		int hashCode = x.GetHashCode();
		x = Y;
		return hashCode ^ x.GetHashCode();
	}

	public int CompareTo(VertexF vertex)
	{
		float y;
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
}
