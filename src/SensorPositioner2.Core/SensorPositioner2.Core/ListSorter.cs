using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ListSorter
{
	public void Sort(List<Vertex2F> data)
	{
		data.Sort(Vertex2F.CompareByY);
	}
}
