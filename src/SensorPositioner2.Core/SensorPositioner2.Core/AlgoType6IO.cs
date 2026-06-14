using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType6IO : IAlgoIO, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public Line LeftBaseLine { get; set; }

	public Line RightBaseLine { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType6IO;

	public AlgoType6IO()
	{
		Point = Vertex2F.Invalid;
	}
}
