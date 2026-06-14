using Prizma.Base;

namespace SensorPositioner2.Core;

internal class LinearRegressionIO : IAlgoIO, IPoint
{
	public AlgoTypeIO Type => AlgoTypeIO.LinearRegression;

	public Vertex2F Point { get; set; }

	public Vertex2F[] Points { get; set; }

	public Line CurrentLine { get; set; }
}
