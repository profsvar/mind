using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LocationChooserType1
{
	public Vertex2F Choose(Vertex2F leftPoint, Vertex2F rightPoint, LocationType type)
	{
		switch (type)
		{
		case LocationType.Left:
			return leftPoint;
		case LocationType.Avg:
		{
			Vertex2F vertex2F = leftPoint.Add(rightPoint);
			return new Vertex2F(0.5 * vertex2F.X, 0.5 * vertex2F.Y);
		}
		case LocationType.Right:
			return rightPoint;
		case LocationType.TopAvg:
			return getTopAvg(leftPoint, rightPoint);
		default:
			return Vertex2F.Invalid;
		}
	}

	private Vertex2F getTopAvg(Vertex2F l, Vertex2F r)
	{
		double y = 0.5 * (l.Y + r.Y);
		return new Vertex2F((l.X < r.X || double.IsNaN(r.X)) ? l.X : r.X, y);
	}
}
