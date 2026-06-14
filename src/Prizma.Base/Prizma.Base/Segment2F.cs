using System;

namespace Prizma.Base;

public class Segment2F
{
	public static readonly Segment2F Invalid = new Segment2F(Vertex2F.Invalid, Vertex2F.Invalid);

	public readonly Vertex2F A;

	public readonly Vertex2F B;

	public bool IsValid
	{
		get
		{
			if (A.IsValid)
			{
				return B.IsValid;
			}
			return false;
		}
	}

	public bool IsZero
	{
		get
		{
			if (IsValid)
			{
				return A.Equals(B);
			}
			return false;
		}
	}

	public Vertex2F Vector => B.Sub(A);

	public double Length => Vector.DistanceToZero;

	public double Length2 => Vector.Distance2ToZero;

	public Segment2F(Vertex2F a, Vertex2F b)
	{
		A = a;
		B = b;
	}

	public bool TestSegmentIntersect(Segment2F segment, out Vertex2F point)
	{
		if (segment == null)
		{
			throw new ArgumentNullException();
		}
		Vertex2F vector = Vector;
		if (Ray2F.GetRaysIntersectPoint(A, vector, segment.A, segment.Vector, out var t, out var u) && t >= 0.0 && t <= 1.0 && u >= 0.0 && u <= 1.0)
		{
			point = A.Add(vector.Scale(t));
			return point.IsValid;
		}
		point = Vertex2F.Invalid;
		return false;
	}
}
