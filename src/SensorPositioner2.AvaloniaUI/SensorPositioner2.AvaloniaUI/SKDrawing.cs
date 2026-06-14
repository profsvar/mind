using System.Collections.Generic;
using Prizma.Base;
using ScottPlot;
using SkiaSharp;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class SKDrawing
{
	private readonly IAxes _axes;

	public SKDrawing(IAxes axes)
	{
		_axes = axes;
	}

	private SKPoint ToPixel(Vertex2F v)
	{
		Coordinates coordinates = new Coordinates(v.X, v.Y);
		return _axes.GetPixel(coordinates).ToSKPoint();
	}

	public void DrawSegments(SKCanvas canvas, Segment2F[] segments, SKPaint paint)
	{
		if (segments != null)
		{
			foreach (Segment2F segment2F in segments)
			{
				canvas.DrawLine(ToPixel(segment2F.A), ToPixel(segment2F.B), paint);
			}
		}
	}

	public void DrawSegment(SKCanvas canvas, Segment2F segment, SKPaint paint)
	{
		if (segment != null)
		{
			canvas.DrawLine(ToPixel(segment.A), ToPixel(segment.B), paint);
		}
	}

	public void DrawCross(SKCanvas canvas, Vertex2F? center, int size, SKPaint paint)
	{
		if (center.HasValue)
		{
			SKPoint sKPoint = ToPixel(center.Value);
			SKPoint[] points = new SKPoint[4]
			{
				new SKPoint(sKPoint.X - (float)size, sKPoint.Y),
				new SKPoint(sKPoint.X + (float)size, sKPoint.Y),
				new SKPoint(sKPoint.X, sKPoint.Y - (float)size),
				new SKPoint(sKPoint.X, sKPoint.Y + (float)size)
			};
			canvas.DrawPoints(SKPointMode.Lines, points, paint);
		}
	}

	public void DrawPoints(SKCanvas canvas, IList<Vertex2F> points, SKPaint paint)
	{
		if (points != null)
		{
			SKPoint[] array = new SKPoint[points.Count];
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				array[i] = ToPixel(points[i]);
			}
			canvas.DrawPoints(SKPointMode.Points, array, paint);
		}
	}

	public void DrawPoint(SKCanvas canvas, Vertex2F? point, SKPaint paint)
	{
		if (point.HasValue)
		{
			canvas.DrawPoint(ToPixel(point.Value), paint);
		}
	}
}
