using System;
using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DepthAnalyzerAlgo
{
	private readonly DepthAnalyzerAlgoJoint _algoJoint;

	private readonly DepthAnalyzerAlgoSurface _algoSurface;

	private readonly DepthAnalyzerAlgoIsAtCenter _algoIsAtCenter;

	public DepthAnalyzerAlgo(double WelschCoeff)
	{
		_algoJoint = new DepthAnalyzerAlgoJoint(WelschCoeff);
		_algoSurface = new DepthAnalyzerAlgoSurface(WelschCoeff);
		_algoIsAtCenter = new DepthAnalyzerAlgoIsAtCenter(WelschCoeff);
	}

	public AlgoType2IO Process(List<Vertex2F> input, DepthAnalyzerParam param, LinkedSystemCoordinateConverter coordinateConverter, double weldingWireDiameter)
	{
		if (input == null)
		{
			throw new ArgumentNullException();
		}
		AlgoType2IO algoType2IO = ((DepthAnalyzerAlgoBase)(param.LocationType switch
		{
			LocationType.Joint => _algoJoint,
			LocationType.Surface => _algoSurface,
			_ => throw new InvalidOperationException(),
		})).Process(input, param, coordinateConverter, weldingWireDiameter);
		if (!algoType2IO.IsAtCenter.HasValue)
		{
			algoType2IO.IsAtCenter = _algoIsAtCenter.Check(input, param, coordinateConverter);
		}
		return algoType2IO;
	}
}
