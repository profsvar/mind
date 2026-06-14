using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IListExtractor
{
	List<Vertex2F> Data { get; }

	bool IsForward { get; }

	int Left { get; }

	int Taken { get; }

	int Index { get; }

	List<Vertex2F> GetNext(int count);

	bool TryGetNextItem(out Vertex2F item);
}
