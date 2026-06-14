using System;
using Prizma.Base;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class LinesDivider
{
	private RotationTransform _rotationTransform;

	private double _angle;

	private Segment2F _segment;

	public Line Line { get; private set; }

	public bool Locate(Line line1, Line line2, double percent)
	{
		preCalculateDirection(line1.Direction, line2.Direction);
		preCalculatePoint(line1, line2);
		Line = getLine(percent);
		return Line.IsValid;
	}

	private void preCalculateDirection(Vertex2F vector1, Vertex2F vector2)
	{
		_rotationTransform = new RotationTransform(vector1.X, vector1.Y);
		Vertex2F vertex2F = _rotationTransform.TransformToNew(vector2);
		_angle = Math.Atan2(vertex2F.Y, vertex2F.X);
	}

	private Vertex2F getDirection(double percent)
	{
		double num = _angle * percent;
		Vertex2F newVertex = new Vertex2F(Math.Cos(num), Math.Sin(num));
		return _rotationTransform.TransformToOld(newVertex);
	}

	private void preCalculatePoint(Line line1, Line line2)
	{
		Vertex2F vertex2F = line1.Direction.Add(line2.Direction);
		Line.LinesIntersect(new Line(new Vertex2F(0.0 - vertex2F.Y, vertex2F.X), line1.Point), line2, out var x, out var y);
		_segment = new Segment2F(line1.Point, new Vertex2F(x, y));
	}

	private Vertex2F getPoint(double percent)
	{
		double num = _angle * percent;
		double num2 = Math.Sin(num) / (Math.Sin(num) + Math.Sin(_angle - num));
		if (!DoubleHelper.IsNumber(num2) && DoubleHelper.IsNumber(num))
		{
			num2 = percent;
		}
		return _segment.A.Add(_segment.Vector.Scale(num2));
	}

	private Line getLine(double percent)
	{
		Vertex2F direction = getDirection(percent);
		Vertex2F point = getPoint(percent);
		return new Line(direction, point);
	}
}
