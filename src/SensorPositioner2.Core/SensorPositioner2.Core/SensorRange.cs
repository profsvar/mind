using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class SensorRange : IEquatable<SensorRange>
{
	public Vertex2F P1 { get; }

	public Vertex2F P2 { get; }

	public Vertex2F P3 { get; }

	public Vertex2F P4 { get; }

	public double Distance => P2.X;

	public double NearWidth => Math.Abs(P1.Y - P4.Y);

	public double FarWidth => Math.Abs(P2.Y - P3.Y);

	public SensorRange(Vertex2F p1, Vertex2F p2, Vertex2F p3, Vertex2F p4)
	{
		if (!p1.IsValid || !p2.IsValid || !p3.IsValid || !p4.IsValid)
		{
			throw new ArgumentOutOfRangeException();
		}
		P1 = p1;
		P2 = p2;
		P3 = p3;
		P4 = p4;
	}

	public override int GetHashCode()
	{
		return P1.GetHashCode() ^ P3.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as SensorRange);
	}

	public bool Equals(SensorRange otherInstance)
	{
		if ((object)otherInstance == null)
		{
			return false;
		}
		if ((object)this == otherInstance)
		{
			return true;
		}
		if (P1.Equals(otherInstance.P1) && P2.Equals(otherInstance.P2) && P3.Equals(otherInstance.P3))
		{
			return P4.Equals(otherInstance.P4);
		}
		return false;
	}

	public static bool operator ==(SensorRange a, SensorRange b)
	{
		return a?.Equals(b) ?? ((object)b == null);
	}

	public static bool operator !=(SensorRange a, SensorRange b)
	{
		return !(a == b);
	}
}
