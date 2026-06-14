using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class LeftCornerAlgoBuilder : AlgoBuilder
{
	private readonly LeftCornerAlgo _algo;

	public LeftCornerAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.LeftCorner.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new LeftCornerAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.LeftCorner.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.LeftCorner, param.State);
	}
}
