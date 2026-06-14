using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IFarthestPointLocator
{
	int Index { get; }

	Vertex2F Point { get; }
}
