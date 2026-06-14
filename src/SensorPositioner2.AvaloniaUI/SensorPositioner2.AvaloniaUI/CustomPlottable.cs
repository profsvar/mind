using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ScottPlot;
using SkiaSharp;

namespace SensorPositioner2.AvaloniaUI;

internal class CustomPlottable : IPlottable
{
	public class PaintableArgs
	{
		public SKCanvas Canvas { get; }

		public SKPaintInstruments Instruments { get; }

		public SKDrawing Drawing { get; }

		public PaintableArgs(SKCanvas canvas, SKPaintInstruments instruments, SKDrawing drawing)
		{
			Canvas = canvas;
			Instruments = instruments;
			Drawing = drawing;
		}
	}

	private readonly SKPaintInstruments _instruments;

	private IAxes _axes;

	private AxisLimits _axisLimits;

	private RenderingSource _renderingSource;

	private SKDrawing _drawing;

	public bool IsVisible { get; set; } = true;


	public IAxes Axes
	{
		get
		{
			return _axes;
		}
		set
		{
			_axes = value;
			Interlocked.Exchange(ref _drawing, new SKDrawing(value));
		}
	}

	public IEnumerable<LegendItem> LegendItems => Enumerable.Empty<LegendItem>();

	public RenderingSource CurrentRenderingSource
	{
		get
		{
			return Interlocked.CompareExchange(ref _renderingSource, null, null);
		}
		set
		{
			Interlocked.Exchange(ref _renderingSource, value);
		}
	}

	public CustomPlottable(SKPaintInstruments instruments)
	{
		_instruments = instruments ?? throw new ArgumentNullException();
		Axes = ScottPlot.Axes.Default;
	}

	public AxisLimits GetAxisLimits()
	{
		return _axisLimits;
	}

	public void SetAxisLimits(AxisLimits val)
	{
		_axisLimits = val;
	}

	public void Render(RenderPack rp)
	{
		RenderingSource currentRenderingSource = CurrentRenderingSource;
		if (currentRenderingSource != null)
		{
			SKCanvas canvas = rp.Canvas;
			SKDrawing sKDrawing = Interlocked.CompareExchange(ref _drawing, null, null);
			sKDrawing.DrawSegments(canvas, currentRenderingSource.SensorRange, _instruments.SensorRangePaint);
			sKDrawing.DrawSegment(canvas, currentRenderingSource.MinWidthLimit, _instruments.WidthLimitPaint);
			sKDrawing.DrawSegment(canvas, currentRenderingSource.MaxWidthLimit, _instruments.WidthLimitPaint);
			sKDrawing.DrawCross(canvas, currentRenderingSource.TargetCenter, _instruments.CrossSize, _instruments.TargetPaint);
			sKDrawing.DrawSegments(canvas, currentRenderingSource.TargetZone, _instruments.TargetPaint);
			sKDrawing.DrawSegment(canvas, currentRenderingSource.WeldingTorchPositionX, _instruments.TargetPaint);
			sKDrawing.DrawSegment(canvas, currentRenderingSource.WeldingTorchPositionY, _instruments.TargetPaint);
			sKDrawing.DrawPoints(canvas, currentRenderingSource.InputPoints, _instruments.InputPointsPaint);
			currentRenderingSource.ResultPaintable?.Paint(new PaintableArgs(canvas, _instruments, sKDrawing));
			sKDrawing.DrawCross(canvas, currentRenderingSource.RecordedPoint, _instruments.CrossSize, _instruments.ShadowResultPaint);
			sKDrawing.DrawCross(canvas, currentRenderingSource.ResultPoint, _instruments.CrossSize, _instruments.ResultPaint);
			sKDrawing.DrawSegment(canvas, currentRenderingSource.ResultSegment, _instruments.ResultPaint);
		}
	}
}
