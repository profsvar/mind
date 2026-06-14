using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IResultType6GraphicElements : IResultGraphicElementsPaintable
{
	Segment2F LeftBaseLine { get; set; }

	Segment2F RightBaseLine { get; set; }

	Vertex2F? Point { get; set; }
}
