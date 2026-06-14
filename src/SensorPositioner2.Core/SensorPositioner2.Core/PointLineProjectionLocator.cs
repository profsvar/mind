using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PointLineProjectionLocator
{
	public Vertex2F Point { get; set; }

	public void Locate(Vertex2F point, Line line)
	{
		Line.LinesIntersect(line, line.GetNormal(point.X, point.Y), out var x, out var y);
		Point = new Vertex2F(x, y);
	}
}
