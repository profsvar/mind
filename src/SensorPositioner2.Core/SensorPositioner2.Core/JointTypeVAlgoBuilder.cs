using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class JointTypeVAlgoBuilder : AlgoBuilder
{
	private readonly JointTypeVAlgo _algo;

	public JointTypeVAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.JointTypeV.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new JointTypeVAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.JointTypeV.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.JointTypeV, param.ParamSource.General.WeldingWireDiameter);
	}
}
