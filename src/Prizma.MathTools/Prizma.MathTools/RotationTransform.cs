using System;
using Prizma.Base;

namespace Prizma.MathTools;

public class RotationTransform
{
	private readonly double _cos;

	private readonly double _sin;

	public RotationTransform(double angleRad)
	{
		_cos = Math.Cos(angleRad);
		_sin = Math.Sin(angleRad);
	}

	public RotationTransform(double cos, double sin)
	{
		_cos = cos;
		_sin = sin;
	}

	public Vertex2F TransformToNew(Vertex2F oldVertex)
	{
		double x = _cos * oldVertex.X + _sin * oldVertex.Y;
		double y = (0.0 - _sin) * oldVertex.X + _cos * oldVertex.Y;
		return new Vertex2F(x, y);
	}

	public Vertex2F TransformToOld(Vertex2F newVertex)
	{
		double x = _cos * newVertex.X - _sin * newVertex.Y;
		double y = _sin * newVertex.X + _cos * newVertex.Y;
		return new Vertex2F(x, y);
	}
}
