using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType2IO : IAlgoIO, IMultiPassWeldable, IPoint
{
	public bool Success { get; set; }

	public Vertex2F Point { get; set; }

	public Line LeftBaseLine { get; set; }

	public Line RightBaseLine { get; set; }

	public Line BottomLine { get; set; }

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

	public double AvgBaseLineAngle { get; set; }

	public double EffectiveLeftSidewallAngle { get; set; }

	public double EffectiveRightSidewallAngle { get; set; }

	public double Depth { get; set; }

	public double DistanceToBaseLines { get; set; }

	public bool? IsAtCenter { get; set; }

	public IMultiPassWeldingIO MultiPassWeldingIO { get; set; }

	public AlgoTypeIO Type => AlgoTypeIO.AlgoType2IO;

	public AlgoType2IO()
	{
		LeftSidewallRay = (RightSidewallRay = Vertex2F.Invalid);
		TopLeftPoint = (TopRightPoint = (BottomLeftPoint = (BottomRightPoint = Vertex2F.Invalid)));
		LeftWeldablePosition = (RightWeldablePosition = (Point = Vertex2F.Invalid));
		AvgBaseLineAngle = (EffectiveLeftSidewallAngle = (EffectiveRightSidewallAngle = double.NaN));
		TotalWidth = (WeldableWidth = (Depth = (DistanceToBaseLines = double.NaN)));
	}

	public void ApplyMultiPass(IMultiPassWeldingIO val)
	{
		MultiPassWeldingIO = val;
		if (Success && Point.IsValid)
		{
			Vertex2F vertex2F = RightWeldablePosition.Sub(LeftWeldablePosition);
			double factor = (val.IsInverted ? (1.0 - val.Position) : val.Position);
			Point = LeftWeldablePosition.Add(vertex2F.Scale(factor));
		}
	}
}
