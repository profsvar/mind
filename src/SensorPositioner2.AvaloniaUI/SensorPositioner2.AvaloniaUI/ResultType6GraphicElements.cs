using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ResultType6GraphicElements : IResultType6GraphicElements, IResultGraphicElementsPaintable
{
	public Segment2F LeftBaseLine { get; set; }

	public Segment2F RightBaseLine { get; set; }

	public Vertex2F? Point { get; set; }

	public void Paint(object obj)
	{
		if (obj is CustomPlottable.PaintableArgs { Canvas: var canvas, Drawing: var drawing, Instruments: var instruments })
		{
			drawing.DrawSegment(canvas, LeftBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawSegment(canvas, RightBaseLine, instruments.DebugLineType1Paint);
			drawing.DrawPoint(canvas, Point, instruments.DebugPointType2Paint);
		}
	}
}
