using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IModbusCoordinateConverter
{
	VertexF GetPoint(Vertex2F source);
}
