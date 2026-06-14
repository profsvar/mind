using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class FlatSurfaceEndAlgoBuilder : AlgoBuilder
{
	private readonly FlatSurfaceEndAlgo _algo;

	public FlatSurfaceEndAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.FlatSurfaceEnd.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new FlatSurfaceEndAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.FlatSurfaceEnd.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.FlatSurfaceEnd);
	}
}
