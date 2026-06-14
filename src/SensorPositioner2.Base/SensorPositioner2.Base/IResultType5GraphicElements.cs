using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IResultType5GraphicElements : IResultGraphicElementsPaintable
{
	IList<Vertex2F> SmoothedPoints { get; set; }

	Segment2F LeftBaseLine { get; set; }

	Segment2F RightBaseLine { get; set; }

	Segment2F PeakLevelA { get; set; }

	Segment2F PeakLevelB { get; set; }

	Vertex2F? LeftTackWeldEdge { get; set; }

	Vertex2F? RightTackWeldEdge { get; set; }

	Vertex2F? Point { get; set; }
}
