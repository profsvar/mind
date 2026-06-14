using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ResultType5GraphicElements : IResultType5GraphicElements, IResultGraphicElementsPaintable
{
	public IList<Vertex2F> SmoothedPoints { get; set; }

	public Segment2F LeftBaseLine { get; set; }

	public Segment2F RightBaseLine { get; set; }

	public Segment2F PeakLevelA { get; set; }

	public Segment2F PeakLevelB { get; set; }

	public Vertex2F? LeftTackWeldEdge { get; set; }

	public Vertex2F? RightTackWeldEdge { get; set; }

	public Vertex2F? Point { get; set; }

	public void Paint(object obj)
	{
		if (obj is CustomPlottable.PaintableArgs { Canvas: var canvas, Drawing: var drawing, Instruments: var instruments })
		{
			drawing.DrawPoints(canvas, SmoothedPoints, instruments.DebugPointType3Paint);
			drawing.DrawSegment(canvas, LeftBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, RightBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, PeakLevelA, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, PeakLevelB, instruments.DebugLineType1Paint);
			drawing.DrawPoint(canvas, LeftTackWeldEdge, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, RightTackWeldEdge, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, Point, instruments.DebugPointType2Paint);
		}
	}
}
