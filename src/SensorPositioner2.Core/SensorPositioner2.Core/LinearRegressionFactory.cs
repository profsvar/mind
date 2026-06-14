using Prizma.Base;
using Prizma.OpenCV;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LinearRegressionFactory
{
	private readonly object _locker = new object();

	private readonly LinearRegressionAdapter _algoXAdapter;

	private readonly LinearRegressionAdapter _algoYAdapter;

	private bool _useExternalCoordinates;

	private ExternalSystemType? _externalSystemType;

	private LinkedSystemCoordinateConverter _coordinateConverter;

	public LinearRegressionFactory(double distance, double distanceSensitivity, double width, double widthSensitivity)
	{
		FitLine.TryGetWelschTypeParam(distance, distanceSensitivity, out var param);
		FitLine.TryGetWelschTypeParam(width, widthSensitivity, out var param2);
		_algoXAdapter = new LinearRegressionAdapter(param);
		_algoYAdapter = new LinearRegressionAdapter(param2);
	}

	public LinearRegressionIO Process(Vertex2F input, IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter, ProcessingState state, LinearRegressionParam param, GeneralParam generalParam)
	{
		LinearRegressionIO linearRegressionIO = new LinearRegressionIO();
		double z = state.LocalPosAlongTheWeld;
		if (generalParam.UseExternalPositionAlongTheWeld)
		{
			z = externalSystemState?.PositionAlongTheWeld ?? double.NaN;
		}
		lock (_locker)
		{
			if (state.CoordinateSystemVersionChanged || state.UseExtPosAlongTheWeldChanged || state.LinearRegressionEnabledChanged || _useExternalCoordinates != param.UseExternalCoordinates || (_useExternalCoordinates && (_externalSystemType != externalSystemState?.Type || _coordinateConverter != coordinateConverter)))
			{
				_useExternalCoordinates = param.UseExternalCoordinates;
				_externalSystemType = externalSystemState?.Type;
				_coordinateConverter = coordinateConverter;
				_algoXAdapter.UpdateAlgo();
				_algoYAdapter.UpdateAlgo();
			}
			RegressionAxisType axisType = param.AxisType;
			_algoXAdapter.UseAlgo = axisType.HasFlag(RegressionAxisType.Height);
			_algoYAdapter.UseAlgo = axisType.HasFlag(RegressionAxisType.Width);
			LinearRegressionAdapter algoXAdapter = _algoXAdapter;
			double minValidPercent2 = (_algoYAdapter.MinValidPercent = param.MinValidPercent);
			algoXAdapter.MinValidPercent = minValidPercent2;
			LinearRegressionAdapter algoXAdapter2 = _algoXAdapter;
			int autoDisableDelay2 = (_algoYAdapter.AutoDisableDelay = param.AutoDisableDelay);
			algoXAdapter2.AutoDisableDelay = autoDisableDelay2;
			Vertex2F3 vertex2F = PreProcessCoordinateConvert(input, z, externalSystemState);
			double x = _algoXAdapter.Process(param.WindowXSize, vertex2F.Z, vertex2F.X, state.LocalTimestamp);
			double y = _algoYAdapter.Process(param.WindowYSize, vertex2F.Z, vertex2F.Y, state.LocalTimestamp);
			linearRegressionIO.Point = PostProcessCoordinateConvert(new Vertex2F(x, y), z, externalSystemState);
			return linearRegressionIO;
		}
	}

	private Vertex2F3 PreProcessCoordinateConvert(Vertex2F input, double z, IExternalSystemState externalSystemState)
	{
		if (!_useExternalCoordinates)
		{
			return input.WithZ(z);
		}
		Vertex2F vertex2F = externalSystemState?.WeldingTorchPosition ?? Vertex2F.Invalid;
		Vertex2F3 vertex2F2 = _coordinateConverter.LocalToExternal(input, vertex2F.WithZ(z));
		return new Vertex2F3(vertex2F2.X, vertex2F2.Y, z);
	}

	private Vertex2F PostProcessCoordinateConvert(Vertex2F input, double z, IExternalSystemState externalSystemState)
	{
		if (!_useExternalCoordinates)
		{
			return input;
		}
		Vertex2F vertex2F = externalSystemState?.WeldingTorchPosition ?? Vertex2F.Invalid;
		return (Vertex2F)_coordinateConverter.ExternalToLocal(input.WithZ(z), vertex2F.WithZ(z));
	}
}
