using System;
using System.Collections.Generic;
using System.Threading;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class Result
{
	private int _refs;

	public List<IAlgoIO> AlgoIOs { get; }

	public ParamSource ParamSource { get; }

	public ProcessingState ProcessingState { get; }

	public IExternalSystemState ExternalSystemState { get; }

	public LinkedSystemCoordinateConverter CoordinateConverter { get; }

	public LS2DProfile SrcProfile { get; }

	public List<Vertex2F> SrcPoints { get; }

	public Vertex2F DefaultPoint { get; set; }

	public Vertex2F RecordedDefaultPoint { get; set; }

	public int MainAlgoIndex { get; set; }

	public IMultiPassWeldable MultiPassWeldable { get; set; }

	public Result(LS2DProfile srcProfile, ParamSource paramSource, ProcessingState processingState, IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter)
		: this(paramSource, processingState, externalSystemState, coordinateConverter)
	{
		if (srcProfile.IsCalibrated != true)
		{
			throw new InvalidOperationException();
		}
		SrcProfile = srcProfile;
		SrcPoints = srcProfile.Points;
	}

	public Result(List<Vertex2F> srcPoints, ParamSource paramSource, ProcessingState processingState, IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter)
		: this(paramSource, processingState, externalSystemState, coordinateConverter)
	{
		SrcPoints = srcPoints ?? throw new ArgumentNullException();
		SrcProfile = default(LS2DProfile);
	}

	private Result(ParamSource paramSource, ProcessingState processingState, IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter)
	{
		if (paramSource == null || processingState == null || coordinateConverter == null)
		{
			throw new ArgumentNullException();
		}
		ParamSource = paramSource;
		ProcessingState = processingState;
		ExternalSystemState = externalSystemState;
		CoordinateConverter = coordinateConverter;
		AlgoIOs = new List<IAlgoIO>();
		DefaultPoint = (RecordedDefaultPoint = Vertex2F.Invalid);
		MainAlgoIndex = -1;
		IncRefs();
	}

	public void Append(IAlgoIO algoIO)
	{
		if (algoIO != null)
		{
			AlgoIOs.Add(algoIO);
		}
	}

	public IAlgoIO GetAlgoIO(AlgoTypeIO algo)
	{
		int count = AlgoIOs.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (AlgoIOs[i].Type == algo)
			{
				return AlgoIOs[i];
			}
		}
		return null;
	}

	public void IncRefs()
	{
		Interlocked.Increment(ref _refs);
	}

	public void SharedDispose()
	{
		if (Interlocked.Decrement(ref _refs) == 0)
		{
			ParamSource.ReleaseSnapshot();
		}
	}
}
