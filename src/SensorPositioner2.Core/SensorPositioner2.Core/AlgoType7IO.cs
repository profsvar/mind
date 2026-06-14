using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType7IO : IAlgoIO, IMultiPassWeldable, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public Line LeftBaseLine { get; set; }

	public Line RightBaseLine { get; set; }

	public Vertex2F LeftSidewallRay { get; set; }

	public Vertex2F RightSidewallRay { get; set; }

	public Vertex2F TopLeftPoint { get; set; }

	public Vertex2F TopRightPoint { get; set; }

	public Vertex2F BottomLeftPoint { get; set; }

	public Vertex2F BottomRightPoint { get; set; }

	public Vertex2F LeftWeldablePosition { get; set; }

	public Vertex2F RightWeldablePosition { get; set; }

	public double TotalWidth { get; set; }

	public double WeldableWidth { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType7IO;

	public AlgoType7IO()
	{
		LeftSidewallRay = (RightSidewallRay = Vertex2F.Invalid);
		TopLeftPoint = (TopRightPoint = (BottomLeftPoint = (BottomRightPoint = Vertex2F.Invalid)));
		LeftWeldablePosition = (RightWeldablePosition = (Point = Vertex2F.Invalid));
		TotalWidth = (WeldableWidth = double.NaN);
	}

	public void ApplyMultiPass(IMultiPassWeldingIO val)
	{
		if (Success && Point.IsValid)
		{
			Vertex2F vertex2F = RightWeldablePosition.Sub(LeftWeldablePosition);
			double factor = (val.IsInverted ? (1.0 - val.Position) : val.Position);
			Point = LeftWeldablePosition.Add(vertex2F.Scale(factor));
		}
	}
}
