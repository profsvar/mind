using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ResultType1GraphicElements : IResultType1GraphicElements, IResultGraphicElementsPaintable
{
	public Segment2F LeftBaseLine { get; set; }

	public Segment2F RightBaseLine { get; set; }

	public Segment2F LocalizedSearchLeftSegment { get; set; }

	public Segment2F LocalizedSearchRightSegment { get; set; }

	public Vertex2F? LeftPoint { get; set; }

	public Vertex2F? RightPoint { get; set; }

	public Vertex2F? MaxAccum { get; set; }

	public Vertex2F? Point { get; set; }

	public void Paint(object obj)
	{
		if (obj is CustomPlottable.PaintableArgs { Canvas: var canvas, Drawing: var drawing, Instruments: var instruments })
		{
			drawing.DrawSegment(canvas, LeftBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, RightBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, LocalizedSearchLeftSegment, instruments.DebugLineType4Paint);
			drawing.DrawSegment(canvas, LocalizedSearchRightSegment, instruments.DebugLineType4Paint);
			drawing.DrawPoint(canvas, LeftPoint, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, RightPoint, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, MaxAccum, instruments.DebugPointType4Paint);
			drawing.DrawPoint(canvas, Point, instruments.DebugPointType2Paint);
		}
	}
}
