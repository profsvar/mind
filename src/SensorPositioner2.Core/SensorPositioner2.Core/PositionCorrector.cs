using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PositionCorrector
{
	public Vertex2F Position { get; set; }

	public bool Correct(Line line1, Line line2, double distance1, double distance2)
	{
		Line correctedLine = GetCorrectedLine(line1, distance1);
		Line correctedLine2 = GetCorrectedLine(line2, distance2);
		Line.LinesIntersect(correctedLine, correctedLine2, out var x, out var y);
		Position = new Vertex2F(x, y);
		return Position.IsValid;
	}

	private static Line GetCorrectedLine(Line line, double distance)
	{
		Vertex2F direction = line.Direction;
		double factor = Math.Abs(distance) / direction.DistanceToZero;
		Vertex2F v = line.Normal.Scale(factor);
		if (v.X >= 0.0)
		{
			v = v.Negate();
		}
		return new Line(direction, line.Point.Add(v));
	}
}
