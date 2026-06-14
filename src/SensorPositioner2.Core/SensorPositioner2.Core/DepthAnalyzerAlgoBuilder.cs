using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class DepthAnalyzerAlgoBuilder : AlgoBuilder
{
	private readonly DepthAnalyzerAlgo _algo;

	public DepthAnalyzerAlgoBuilder(double distance)
	{
		double lineSensitivity = Sys.Instance.ParamSource.DepthAnalyzer.LineSensitivity;
		FitLine.TryGetWelschTypeParam(distance, lineSensitivity, out var param);
		_algo = new DepthAnalyzerAlgo(param);
	}

	protected override bool ShouldProcess(ProcessParam param)
	{
		return param.ParamSource.DepthAnalyzer.IsEnabled;
	}

	protected override IAlgoIO DoProcess(ProcessParam param)
	{
		return _algo.Process(param.Input, param.ParamSource.DepthAnalyzer, param.CoordinateConverter, param.ParamSource.General.WeldingWireDiameter);
	}
}
