using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal class SensorProcessingManager
{
	private readonly ProcessingManager _manager;

	private readonly CoordinateConverterManager _coordinateConverterManager;

	private readonly IMultiPassWeldingProcessable _multiPassWeldingProcessable;

	private readonly MainAlgoProcessable _mainAlgoProcessable;

	public SensorProcessingManager(ProcessingManager manager, CoordinateConverterManager coordinateConverterManager, IMultiPassWeldingProcessable multiPassWeldingProcessable)
	{
		if (manager == null || coordinateConverterManager == null || multiPassWeldingProcessable == null)
		{
			throw new ArgumentNullException();
		}
		_manager = manager;
		_coordinateConverterManager = coordinateConverterManager;
		_multiPassWeldingProcessable = multiPassWeldingProcessable;
		_mainAlgoProcessable = new MainAlgoProcessable(manager.Distance, manager.Width);
	}

	public Result DoProcess(LS2DProfile profile, ParamSource paramSource, IExternalSystemState externalSystemState, ProcessingState processingState)
	{
		ExternalSystemType type = externalSystemState?.Type ?? ((ExternalSystemType)(-1));
		LinkedSystemCoordinateConverter converter = _coordinateConverterManager.GetConverter(type, paramSource);
		Result result = new Result(profile, paramSource, processingState, externalSystemState, converter);
		List<Vertex2F> input = new List<Vertex2F>(profile.Points);
		IAlgoIO algoIO = _manager.ProcessProfileSmoother(input, paramSource.ProfileSmoother);
		result.Append(algoIO);
		if (algoIO != null)
		{
			input = ((ProfileSmootherIO)algoIO).Points;
		}
		algoIO = _manager.ProcessWidthFilter(input, paramSource.WidthFilter);
		result.Append(algoIO);
		if (algoIO != null)
		{
			input = ((WidthFilterIO)algoIO).Points;
		}
		AlgoBuilder.ProcessParam param = new AlgoBuilder.ProcessParam(input, paramSource, converter, processingState);
		algoIO = _mainAlgoProcessable.Process(processingState.ProfileType, param);
		if (algoIO == null)
		{
			result.SharedDispose();
			return null;
		}
		if (algoIO is IMultiPassWeldable multiPassWeldable)
		{
			result.MultiPassWeldable = multiPassWeldable;
			_multiPassWeldingProcessable.Process(multiPassWeldable, paramSource, processingState);
		}
		result.Append(algoIO);
		result.MainAlgoIndex = checked(result.AlgoIOs.Count - 1);
		Vertex2F vertex2F = ((algoIO is IPoint point) ? point.Point : Vertex2F.Invalid);
		Vertex2F vertex2F2 = vertex2F;
		algoIO = _manager.ProcessPointSmootherBeginning(vertex2F, paramSource.PointSmootherBeginning, processingState);
		result.Append(algoIO);
		if (algoIO is IPoint point2)
		{
			vertex2F2 = point2.Point;
		}
		algoIO = _manager.ProcessLinearRegression(vertex2F2, paramSource.LinearRegression, paramSource.General, externalSystemState, converter, processingState);
		result.Append(algoIO);
		if (algoIO is IPoint point3)
		{
			vertex2F2 = point3.Point;
			vertex2F = vertex2F2;
		}
		algoIO = _manager.ProcessRandomOutlierFilter(vertex2F2, paramSource.RandomOutlierFilter, processingState);
		result.Append(algoIO);
		if (algoIO is IPoint point4)
		{
			vertex2F2 = point4.Point;
			vertex2F = vertex2F2;
		}
		algoIO = _manager.ProcessPointSmootherEnding(vertex2F, paramSource.PointSmootherEnding, processingState);
		result.Append(algoIO);
		if (algoIO is IPoint point5)
		{
			vertex2F2 = point5.Point;
		}
		vertex2F2 = _manager.EnforceStepLimits(vertex2F2, processingState.LastPoint, paramSource.General);
		result.DefaultPoint = vertex2F2;
		return result;
	}
}
