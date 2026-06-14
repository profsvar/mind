using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class JointProjectionAlgoBuilder : AlgoBuilder
{
	private readonly JointProjectionAlgo _algo;

	public JointProjectionAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.JointProjection.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new JointProjectionAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.JointProjection.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.JointProjection, param.State);
	}
}
