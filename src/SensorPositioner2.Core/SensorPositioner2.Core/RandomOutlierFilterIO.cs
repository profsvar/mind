using Prizma.Base;

namespace SensorPositioner2.Core;

internal class RandomOutlierFilterIO : IAlgoIO, IPoint
{
	public AlgoTypeIO Type => AlgoTypeIO.RandomOutlierFilter;

	public Vertex2F Point { get; set; }
}
