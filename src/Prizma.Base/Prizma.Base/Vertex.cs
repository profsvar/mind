using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit)]
public struct Vertex : IEquatable<Vertex>
{
	public static readonly Vertex Zero = new Vertex(0, 0);

	[FieldOffset(0)]
	public readonly int X;

	[FieldOffset(4)]
	public readonly int Y;

	public Vertex(int x, int y)
	{
		X = x;
		Y = y;
	}

	public Vertex Add(Vertex v)
	{
		return checked(new Vertex(X + v.X, Y + v.Y));
	}

	public Vertex Sub(Vertex v)
	{
		return checked(new Vertex(X - v.X, Y - v.Y));
	}

	public override bool Equals(object obj)
	{
		if (obj is Vertex comp)
		{
			return Equals(comp);
		}
		return false;
	}

	public bool Equals(Vertex comp)
	{
		if (X == comp.X)
		{
			return Y == comp.Y;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int x = X;
		int hashCode = x.GetHashCode();
		x = Y;
		return hashCode ^ x.GetHashCode();
	}

	public static bool operator ==(Vertex a, Vertex b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Vertex a, Vertex b)
	{
		return !(a == b);
	}
}
