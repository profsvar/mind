using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IResultType1GraphicElements : IResultGraphicElementsPaintable
{
	Segment2F LeftBaseLine { get; set; }

	Segment2F RightBaseLine { get; set; }

	Segment2F LocalizedSearchLeftSegment { get; set; }

	Segment2F LocalizedSearchRightSegment { get; set; }

	Vertex2F? LeftPoint { get; set; }

	Vertex2F? RightPoint { get; set; }

	Vertex2F? MaxAccum { get; set; }

	Vertex2F? Point { get; set; }
}
