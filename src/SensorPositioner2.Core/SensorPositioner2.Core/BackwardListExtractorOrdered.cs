using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class BackwardListExtractorOrdered : BackwardListExtractor
{
	public BackwardListExtractorOrdered(List<Vertex2F> data)
		: base(data)
	{
	}

	public BackwardListExtractorOrdered(List<Vertex2F> data, int startIndex)
		: base(data, startIndex)
	{
	}

	public BackwardListExtractorOrdered(List<Vertex2F> data, int startIndex, int maxCount)
		: base(data, startIndex, maxCount)
	{
	}

	public override List<Vertex2F> GetNext(int count)
	{
		List<Vertex2F> next = base.GetNext(count);
		next?.Reverse();
		return next;
	}
}
