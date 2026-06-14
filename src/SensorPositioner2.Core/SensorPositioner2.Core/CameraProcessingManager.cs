using System;
using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class CameraProcessingManager
{
	private readonly ProcessingManager _manager;

	private readonly CoordinateConverterManager _coordinateConverterManager;

	private readonly JointWithoutSpaceAlgo1D _algo;

	public CameraProcessingManager(ProcessingManager manager, CoordinateConverterManager coordinateConverterManager, double pixelSize)
	{
		if (manager == null || coordinateConverterManager == null)
		{
			throw new ArgumentNullException();
		}
		_manager = manager;
		_coordinateConverterManager = coordinateConverterManager;
		_algo = new JointWithoutSpaceAlgo1D(pixelSize);
	}

	public Result DoProcess(VideoSubFrame videoFrame, ParamSource paramSource, IExternalSystemState externalSystemState, ProcessingState processingState)
	{
		if (processingState.ProfileType != ProfileType.JointWithoutSpace)
		{
			return null;
		}
		ExternalSystemType type = externalSystemState?.Type ?? ((ExternalSystemType)(-1));
		LinkedSystemCoordinateConverter converter = _coordinateConverterManager.GetConverter(type, paramSource);
		Result result = new Result(new List<Vertex2F>(), paramSource, processingState, externalSystemState, converter);
		IAlgoIO algoIO = ProcessJointWithoutSpace(videoFrame, paramSource);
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
		result.DefaultPoint = vertex2F2;
		return result;
	}

	private AlgoType4IO ProcessJointWithoutSpace(VideoSubFrame subFrame, ParamSource paramSource)
	{
		JointWithoutSpaceParam jointWithoutSpace = paramSource.JointWithoutSpace;
		return _algo.Process(subFrame, jointWithoutSpace);
	}
}
