using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class CornerJointAlgoBuilder : AlgoBuilder
{
	private readonly CornerJointAlgo _algo;

	public CornerJointAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.CornerJoint.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new CornerJointAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.CornerJoint.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.CornerJoint);
	}
}
