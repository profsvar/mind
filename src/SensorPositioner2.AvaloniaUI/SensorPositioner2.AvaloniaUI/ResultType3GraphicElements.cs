using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ResultType3GraphicElements : IResultType3GraphicElements, IResultGraphicElementsPaintable
{
	public Segment2F BaseLine { get; set; }

	public void Paint(object obj)
	{
		if (obj is CustomPlottable.PaintableArgs { Canvas: var canvas, Drawing: var drawing, Instruments: var instruments })
		{
			drawing.DrawSegment(canvas, BaseLine, instruments.DebugLineType1Paint);
		}
	}
}
