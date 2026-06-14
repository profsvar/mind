using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ResultType2GraphicElements : IResultType2GraphicElements, IResultGraphicElementsPaintable
{
	public Segment2F LeftBaseLine { get; set; }

	public Segment2F RightBaseLine { get; set; }

	public Segment2F Bottom { get; set; }

	public Segment2F LeftSidewall { get; set; }

	public Segment2F RightSidewall { get; set; }

	public Vertex2F? TopLeftPoint { get; set; }

	public Vertex2F? TopRightPoint { get; set; }

	public Vertex2F? BottomLeftPoint { get; set; }

	public Vertex2F? BottomRightPoint { get; set; }

	public Vertex2F? Point { get; set; }

	public void Paint(object obj)
	{
		if (obj is CustomPlottable.PaintableArgs { Canvas: var canvas, Drawing: var drawing, Instruments: var instruments })
		{
			drawing.DrawSegment(canvas, LeftBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, RightBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, Bottom, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, LeftSidewall, instruments.DebugLineType3Paint);
			drawing.DrawSegment(canvas, RightSidewall, instruments.DebugLineType3Paint);
			drawing.DrawPoint(canvas, TopLeftPoint, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, TopRightPoint, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, BottomLeftPoint, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, BottomRightPoint, instruments.DebugPointType1Paint);
			drawing.DrawPoint(canvas, Point, instruments.DebugPointType2Paint);
		}
	}
}
