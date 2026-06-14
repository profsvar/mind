using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class FarthestPointLocatorType2 : IFarthestPointLocator
{
	public int Index { get; set; }

	public Vertex2F Point { get; set; }

	public void Locate(List<Vertex2F> data, int leftIdx, int rightIdx)
	{
		Index = checked(leftIdx + rightIdx) / 2;
		Point = data[Index];
	}
}
