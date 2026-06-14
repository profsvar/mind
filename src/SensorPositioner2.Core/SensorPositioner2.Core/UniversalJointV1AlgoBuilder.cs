using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class UniversalJointV1AlgoBuilder : AlgoBuilder
{
	private readonly UniversalJointV1Algo _algo;

	public UniversalJointV1AlgoBuilder(double distance, double width)
	{
		double lineSensitivity = Sys.Instance.ParamSource.UniversalJointV1.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new UniversalJointV1Algo(param, width);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.UniversalJointV1.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.UniversalJointV1);
	}
}
