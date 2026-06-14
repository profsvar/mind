using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class AlgoType1IO : IAlgoIO, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public Line LeftBaseLine { get; set; }

	public Line LeftLine { get; set; }

	public Line RightBaseLine { get; set; }

	public Line RightLine { get; set; }

	public LocationType LocationType { get; set; }

	public Vertex2F LeftPoint { get; set; }

	public Vertex2F RightPoint { get; set; }

	public Vertex2F AccumMax { get; set; }

	public double LocalizedSearchLeftEdge { get; set; }

	public double LocalizedSearchRightEdge { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType1IO;

	public AlgoType1IO()
	{
		LeftPoint = (RightPoint = (AccumMax = (Point = Vertex2F.Invalid)));
		LocalizedSearchLeftEdge = (LocalizedSearchRightEdge = double.NaN);
	}
}
