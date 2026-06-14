using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ProfileSmootherIO : IAlgoIO
{
	public AlgoTypeIO Type => AlgoTypeIO.ProfileSmoother;

	public List<Vertex2F> Points { get; set; }
}
