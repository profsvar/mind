using System;

namespace Prizma.Base;

public class Ray2F
{
	public static readonly Ray2F Invalid = new Ray2F(Vertex2F.Invalid, Vertex2F.Invalid);

	public readonly Vertex2F A;

	public readonly Vertex2F Vector;

	public bool IsValid
	{
		get
		{
			if (A.IsValid)
			{
				return Vector.IsValid;
			}
			return false;
		}
	}

	public Ray2F(Vertex2F a, Vertex2F vector)
	{
		A = a;
		Vector = vector;
	}

	public Ray2F NegateDirection()
	{
		return new Ray2F(A, Vector.Negate());
	}

	public bool TestRayIntersect(Ray2F ray, out Vertex2F point)
	{
		if (ray == null)
		{
			throw new ArgumentNullException();
		}
		if (GetRaysIntersectPoint(A, Vector, ray.A, ray.Vector, out var t, out var u) && t >= 0.0 && u >= 0.0)
		{
			point = A.Add(Vector.Scale(t));
			return point.IsValid;
		}
		point = Vertex2F.Invalid;
		return false;
	}

	public bool TestSegmentIntersect(Segment2F segment, out Vertex2F point)
	{
		if (segment == null)
		{
			throw new ArgumentNullException();
		}
		if (GetRaysIntersectPoint(A, Vector, segment.A, segment.Vector, out var t, out var u) && t >= 0.0 && u >= 0.0 && u <= 1.0)
		{
			point = A.Add(Vector.Scale(t));
			return point.IsValid;
		}
		point = Vertex2F.Invalid;
		return false;
	}

	public static bool GetRaysIntersectPoint(Vertex2F A1, Vertex2F R, Vertex2F A2, Vertex2F S, out double t, out double u)
	{
		Vertex2F vertex2F = A2.Sub(A1);
		double num = 1.0 / R.CrossProduct(S);
		t = vertex2F.CrossProduct(S) * num;
		u = vertex2F.CrossProduct(R) * num;
		if (DoubleHelper.IsNumber(t))
		{
			return DoubleHelper.IsNumber(u);
		}
		return false;
	}
}
