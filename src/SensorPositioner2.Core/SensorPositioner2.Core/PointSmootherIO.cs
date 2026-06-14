using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PointSmootherIO : IAlgoIO, IPoint
{
	public AlgoTypeIO Type => AlgoTypeIO.PointSmoother;

	public Vertex2F Point { get; set; }
}
