using System;
using ScottPlot;
using SkiaSharp;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class CustomZoomRectangle : IZoomRectangle
{
	private readonly Plot _plot;

	public bool IsVisible { get; set; }

	private FillStyle FillStyle { get; set; }

	public LineStyle LineStyle { get; set; }

	public Pixel MouseDown { get; set; }

	public Pixel MouseUp { get; set; }

	public bool HorizontalSpan { get; set; }

	public bool VerticalSpan { get; set; }

	public CustomZoomRectangle(Plot plot)
	{
		_plot = plot ?? throw new ArgumentNullException();
		FillStyle = new FillStyle
		{
			IsVisible = false
		};
		LineStyle = new LineStyle
		{
			Color = new Color(0, 0, 0),
			Width = 1f,
			AntiAlias = false,
			Pattern = LinePattern.DenselyDashed
		};
	}

	public void Apply(IXAxis xAxis)
	{
		if (!HorizontalSpan)
		{
			PixelRect dataRect = _plot.RenderManager.LastRender.DataRect;
			double coordinate = xAxis.GetCoordinate(MouseDown.X, dataRect);
			double coordinate2 = xAxis.GetCoordinate(MouseUp.X, dataRect);
			double num = Math.Min(coordinate, coordinate2);
			double num2 = Math.Max(coordinate, coordinate2);
			CoordinateRange range = (xAxis.IsInverted() ? new CoordinateRange(num2, num) : new CoordinateRange(num, num2));
			xAxis.Range.Set(range);
		}
	}

	public void Apply(IYAxis yAxis)
	{
		if (!VerticalSpan)
		{
			PixelRect dataRect = _plot.RenderManager.LastRender.DataRect;
			double coordinate = yAxis.GetCoordinate(MouseDown.Y, dataRect);
			double coordinate2 = yAxis.GetCoordinate(MouseUp.Y, dataRect);
			double num = Math.Min(coordinate, coordinate2);
			double num2 = Math.Max(coordinate, coordinate2);
			CoordinateRange range = (yAxis.IsInverted() ? new CoordinateRange(num2, num) : new CoordinateRange(num, num2));
			yAxis.Range.Set(range);
		}
	}

	public void Render(RenderPack rp)
	{
		SKCanvas canvas = rp.Canvas;
		PixelRect dataRect = rp.DataRect;
		SKRect rect = new SKRect(MouseDown.X, MouseDown.Y, MouseUp.X, MouseUp.Y);
		rp.CanvasState.Save();
		canvas.ClipRect(dataRect.ToSKRect());
		if (HorizontalSpan)
		{
			rect.Left = dataRect.Left;
			rect.Right = dataRect.Right;
		}
		if (VerticalSpan)
		{
			rect.Bottom = dataRect.Bottom;
			rect.Top = dataRect.Top;
		}
		Drawing.FillRectangle(canvas, rect.ToPixelRect(), rp.Paint, FillStyle);
		Drawing.DrawRectangle(canvas, rect.ToPixelRect(), rp.Paint, LineStyle);
		rp.CanvasState.Restore();
	}
}
