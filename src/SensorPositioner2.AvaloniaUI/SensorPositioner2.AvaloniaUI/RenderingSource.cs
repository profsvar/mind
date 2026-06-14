using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class RenderingSource
{
	public Segment2F[] SensorRange { get; set; }

	public Segment2F MinWidthLimit { get; set; }

	public Segment2F MaxWidthLimit { get; set; }

	public Vertex2F? TargetCenter { get; set; }

	public Segment2F[] TargetZone { get; set; }

	public Segment2F WeldingTorchPositionX { get; set; }

	public Segment2F WeldingTorchPositionY { get; set; }

	public IList<Vertex2F> InputPoints { get; set; }

	public Vertex2F? ResultPoint { get; set; }

	public Segment2F ResultSegment { get; set; }

	public Vertex2F? RecordedPoint { get; set; }

	public IResultGraphicElementsPaintable ResultPaintable { get; set; }

	public RenderingSource Clone()
	{
		return new RenderingSource
		{
			SensorRange = SensorRange,
			MinWidthLimit = MinWidthLimit,
			MaxWidthLimit = MaxWidthLimit,
			TargetCenter = TargetCenter,
			TargetZone = TargetZone,
			WeldingTorchPositionX = WeldingTorchPositionX,
			WeldingTorchPositionY = WeldingTorchPositionY,
			InputPoints = InputPoints,
			ResultPoint = ResultPoint,
			ResultSegment = ResultSegment,
			RecordedPoint = RecordedPoint,
			ResultPaintable = ResultPaintable
		};
	}
}
