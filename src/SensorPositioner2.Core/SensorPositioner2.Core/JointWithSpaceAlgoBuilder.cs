using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class JointWithSpaceAlgoBuilder : AlgoBuilder
{
	private readonly JointWithSpaceAlgo _algo;

	public JointWithSpaceAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.JointWithSpace.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new JointWithSpaceAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.JointWithSpace.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.JointWithSpace, param.State);
	}
}
