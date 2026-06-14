using System.Threading;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class RandomOutlierFilterFactory
{
	private RandomOutlierFilterAlgo _algo;

	public RandomOutlierFilterIO Process(Vertex2F input, ProcessingState state, RandomOutlierFilterParam param)
	{
		RandomOutlierFilterAlgo randomOutlierFilterAlgo = Interlocked.CompareExchange(ref _algo, null, null);
		if (randomOutlierFilterAlgo == null || state.RandomOutlierFilterEnabledChanged || state.CoordinateSystemVersionChanged || randomOutlierFilterAlgo.FilterSize != param.FilterSize)
		{
			randomOutlierFilterAlgo = new RandomOutlierFilterAlgo(param.FilterSize);
			Interlocked.Exchange(ref _algo, randomOutlierFilterAlgo);
		}
		return new RandomOutlierFilterIO
		{
			Point = randomOutlierFilterAlgo.Next(input, param.Radius)
		};
	}
}
