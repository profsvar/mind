using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType3IO : IAlgoIO, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public Line BaseLine { get; set; }

	public double DistanceToBaseLine { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType3IO;

	public AlgoType3IO()
	{
		Point = Vertex2F.Invalid;
	}
}
