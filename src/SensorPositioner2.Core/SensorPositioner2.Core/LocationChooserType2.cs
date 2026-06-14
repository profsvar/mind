using Prizma.Base;

namespace SensorPositioner2.Core;

internal class LocationChooserType2
{
	public Vertex2F Point { get; set; }

	public Line Line { get; set; }

	public void Choose(Vertex2F leftPoint, Vertex2F rightPoint, Line leftLine, Line rightLine)
	{
		if (leftPoint.X < rightPoint.X)
		{
			Point = leftPoint;
			Line = rightLine;
		}
		else
		{
			Point = rightPoint;
			Line = leftLine;
		}
	}
}
