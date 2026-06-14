using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType4IO : IAlgoIO, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public VideoFrame32 Image { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType4IO;

	public AlgoType4IO()
	{
		Point = Vertex2F.Invalid;
	}
}
