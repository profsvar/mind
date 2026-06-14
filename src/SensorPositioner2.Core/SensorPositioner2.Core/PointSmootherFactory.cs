using System.Threading;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PointSmootherFactory
{
	private PointSmootherAlgo _algo;

	public PointSmootherIO Process(Vertex2F input, ProcessingState state, PointSmootherParam param)
	{
		PointSmootherAlgo pointSmootherAlgo = Interlocked.CompareExchange(ref _algo, null, null);
		bool flag = ((param.Type == ParamType.PointSmootherBeginning) ? state.PointSmoother1EnabledChanged : state.PointSmoother2EnabledChanged);
		int smoothFilterSize = param.SmoothFilterSize;
		int medianFilterHalfSize = param.MedianFilterHalfSize;
		if (pointSmootherAlgo == null || flag || pointSmootherAlgo.SmoothFilterSize != smoothFilterSize || pointSmootherAlgo.MedianFilterHalfSize != medianFilterHalfSize)
		{
			pointSmootherAlgo = new PointSmootherAlgo(smoothFilterSize, medianFilterHalfSize);
			Interlocked.Exchange(ref _algo, pointSmootherAlgo);
		}
		return new PointSmootherIO
		{
			Point = pointSmootherAlgo.Next(input)
		};
	}
}
