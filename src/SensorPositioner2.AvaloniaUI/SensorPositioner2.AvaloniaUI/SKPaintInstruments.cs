using System;
using SkiaSharp;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class SKPaintInstruments : IDisposable
{
	public SKPaint SensorRangePaint { get; }

	public SKPaint WidthLimitPaint { get; }

	public SKPaint TargetPaint { get; }

	public SKPaint InputPointsPaint { get; }

	public SKPaint ShadowResultPaint { get; }

	public SKPaint ResultPaint { get; }

	public SKPaint DebugLineType1Paint { get; }

	public SKPaint DebugLineType2Paint { get; }

	public SKPaint DebugLineType3Paint { get; }

	public SKPaint DebugLineType4Paint { get; }

	public SKPaint DebugPointType1Paint { get; }

	public SKPaint DebugPointType2Paint { get; }

	public SKPaint DebugPointType3Paint { get; }

	public SKPaint DebugPointType4Paint { get; }

	public int CrossSize { get; } = 7;


	public SKPaintInstruments()
	{
		SensorRangePaint = new SKPaint
		{
			Color = SKColors.Red,
			StrokeWidth = 2f
		};
		WidthLimitPaint = new SKPaint
		{
			Color = SKColors.Green,
			StrokeWidth = 2f,
			PathEffect = SKPathEffect.CreateDash(new float[2] { 5f, 2f }, 7f)
		};
		TargetPaint = new SKPaint
		{
			Color = SKColors.Green,
			StrokeWidth = 2f
		};
		InputPointsPaint = new SKPaint
		{
			Color = SKColors.Blue,
			StrokeWidth = 2f
		};
		ShadowResultPaint = new SKPaint
		{
			Color = SKColors.Gray,
			StrokeWidth = 2f
		};
		DebugLineType1Paint = new SKPaint
		{
			Color = SKColors.Black
		};
		DebugLineType2Paint = new SKPaint
		{
			Color = SKColors.Red
		};
		DebugLineType3Paint = new SKPaint
		{
			Color = SKColors.SandyBrown
		};
		DebugLineType4Paint = new SKPaint
		{
			Color = SKColors.Blue
		};
		DebugPointType1Paint = new SKPaint
		{
			Color = SKColors.Blue,
			StrokeWidth = 4f
		};
		DebugPointType2Paint = new SKPaint
		{
			Color = SKColors.Black,
			StrokeWidth = 7f
		};
		DebugPointType4Paint = new SKPaint
		{
			Color = SKColors.Red,
			StrokeWidth = 2f
		};
		ResultPaint = SensorRangePaint;
		DebugPointType3Paint = TargetPaint;
	}

	public void Dispose()
	{
		SensorRangePaint.Dispose();
		WidthLimitPaint.Dispose();
		TargetPaint.Dispose();
		InputPointsPaint.Dispose();
		ShadowResultPaint.Dispose();
		ResultPaint.Dispose();
		DebugLineType1Paint.Dispose();
		DebugLineType2Paint.Dispose();
		DebugLineType3Paint.Dispose();
		DebugLineType4Paint.Dispose();
		DebugPointType1Paint.Dispose();
		DebugPointType2Paint.Dispose();
		DebugPointType3Paint.Dispose();
		DebugPointType4Paint.Dispose();
	}
}
