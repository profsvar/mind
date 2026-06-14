using System;
using Prizma.Base;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class SidewallLocator
{
	public Line SideLine { get; private set; }

	public bool Locate(Line line, Vertex2F point, double angle)
	{
		Vertex2F dirVector = new RotationTransform(angle * (Math.PI / 180.0)).TransformToOld(line.Normal);
		SideLine = new Line(dirVector, point);
		return SideLine.IsValid;
	}

	public double CalcEffectiveAngle(Line baseLine, Line sideLine)
	{
		Vertex2F vertex2F = baseLine.Normal.Normalize();
		Vertex2F v = sideLine.Direction.Normalize();
		if (vertex2F.DotProduct(v) < 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		return Math.Asin(Utils.Clamp(vertex2F.CrossProduct(v), -1.0, 1.0)) * (180.0 / Math.PI);
	}
}
