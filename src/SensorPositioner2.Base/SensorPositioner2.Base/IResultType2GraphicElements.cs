using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IResultType2GraphicElements : IResultGraphicElementsPaintable
{
	Segment2F LeftBaseLine { get; set; }

	Segment2F RightBaseLine { get; set; }

	Segment2F Bottom { get; set; }

	Segment2F LeftSidewall { get; set; }

	Segment2F RightSidewall { get; set; }

	Vertex2F? TopLeftPoint { get; set; }

	Vertex2F? TopRightPoint { get; set; }

	Vertex2F? BottomLeftPoint { get; set; }

	Vertex2F? BottomRightPoint { get; set; }

	Vertex2F? Point { get; set; }
}
