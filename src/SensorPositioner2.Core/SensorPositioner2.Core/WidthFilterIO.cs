using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class WidthFilterIO : IAlgoIO
{
	public AlgoTypeIO Type => AlgoTypeIO.WidthFilter;

	public List<Vertex2F> Points { get; set; }
}
