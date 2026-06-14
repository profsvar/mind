using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class SensorRangeProvider
{
	private readonly Segment2F[] _rangeBounds;

	private SensorRange _range;

	public bool IsEmpty => _range == null;

	public Segment2F[] RangeBounds
	{
		get
		{
			if (!IsEmpty)
			{
				return ArrayHelper.ArrayCopy(_rangeBounds);
			}
			return null;
		}
	}

	public SensorRangeProvider()
	{
		_rangeBounds = new Segment2F[4];
	}

	public void UpdateSensorRange(SensorRange range)
	{
		_range = range;
		if (!IsEmpty)
		{
			_rangeBounds[0] = new Segment2F(range.P1, range.P2);
			_rangeBounds[1] = new Segment2F(range.P2, range.P3);
			_rangeBounds[2] = new Segment2F(range.P3, range.P4);
			_rangeBounds[3] = new Segment2F(range.P4, range.P1);
		}
	}

	public bool TryGetMinBoundingRectangle(out Rectangle2F rectangle)
	{
		if (IsEmpty)
		{
			rectangle = default(Rectangle2F);
			return false;
		}
		double num = Math.Min(_range.P3.Y, _range.P4.Y);
		double num2 = Math.Max(_range.P1.Y, _range.P2.Y);
		rectangle = new Rectangle2F(0.0, num, _range.Distance, num2 - num);
		return true;
	}

	public bool TryIntersectWithLine(Line line, out Segment2F segment)
	{
		if (IsEmpty || line == null)
		{
			segment = null;
			return false;
		}
		double num = double.PositiveInfinity;
		double num2 = double.NegativeInfinity;
		Vertex2F point = line.Point;
		Vertex2F direction = line.Direction;
		Segment2F[] rangeBounds = _rangeBounds;
		foreach (Segment2F segment2F in rangeBounds)
		{
			if (Ray2F.GetRaysIntersectPoint(point, direction, segment2F.A, segment2F.Vector, out var t, out var u) && u >= 0.0 && u <= 1.0)
			{
				if (t < num)
				{
					num = t;
				}
				if (t > num2)
				{
					num2 = t;
				}
			}
		}
		Vertex2F a = point.Add(direction.Scale(num));
		Vertex2F b = point.Add(direction.Scale(num2));
		segment = new Segment2F(a, b);
		return segment.IsValid;
	}

	public bool TryIntersectWithRay(Ray2F ray, out Segment2F segment)
	{
		segment = null;
		if (IsEmpty || ray == null)
		{
			return false;
		}
		double num = double.PositiveInfinity;
		double num2 = double.NegativeInfinity;
		Vertex2F a = ray.A;
		Vertex2F vector = ray.Vector;
		Segment2F[] rangeBounds = _rangeBounds;
		foreach (Segment2F segment2F in rangeBounds)
		{
			if (Ray2F.GetRaysIntersectPoint(a, vector, segment2F.A, segment2F.Vector, out var t, out var u) && u >= 0.0 && u <= 1.0)
			{
				if (t < num)
				{
					num = t;
				}
				if (t > num2)
				{
					num2 = t;
				}
			}
		}
		if (num2 >= 0.0)
		{
			num = Math.Max(0.0, num);
			Vertex2F a2 = a.Add(vector.Scale(num));
			Vertex2F b = a.Add(vector.Scale(num2));
			segment = new Segment2F(a2, b);
			return segment.IsValid;
		}
		return false;
	}

	public Segment2F GetVertical(double x)
	{
		if (DoubleHelper.IsNumber(x))
		{
			Line line = new Line(x, 0.0, x, 1.0);
			if (TryIntersectWithLine(line, out var segment))
			{
				return segment;
			}
		}
		return null;
	}

	public Segment2F GetHorizontal(double y)
	{
		if (DoubleHelper.IsNumber(y))
		{
			Line line = new Line(0.0, y, 1.0, y);
			if (TryIntersectWithLine(line, out var segment))
			{
				return segment;
			}
		}
		return null;
	}

	public Segment2F GetLineSegment(Line line)
	{
		if (!TryIntersectWithLine(line, out var segment))
		{
			return null;
		}
		return segment;
	}

	public Segment2F GetRaySegment(Ray2F ray)
	{
		if (!TryIntersectWithRay(ray, out var segment))
		{
			return null;
		}
		return segment;
	}
}
