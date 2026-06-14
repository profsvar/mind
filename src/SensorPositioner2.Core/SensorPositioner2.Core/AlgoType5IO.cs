using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType5IO : IAlgoIO, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public List<Vertex2F> SmoothedPoints { get; set; }

	public bool IsTackWeld { get; set; }

	public Line LeftBaseLine { get; set; }

	public Line RightBaseLine { get; set; }

	public Vertex2F LeftTackWeldEdge { get; set; }

	public Vertex2F RightTackWeldEdge { get; set; }

	public double PeakLevel { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType5IO;

	public AlgoType5IO()
	{
		Point = (LeftTackWeldEdge = (RightTackWeldEdge = Vertex2F.Invalid));
		PeakLevel = double.NaN;
	}
}
