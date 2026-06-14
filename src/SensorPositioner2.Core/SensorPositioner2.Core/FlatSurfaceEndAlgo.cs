using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class FlatSurfaceEndAlgo
{
	private readonly ListSorter _listSorter = new ListSorter();

	private readonly FlatSurfaceEndSubAlgo _algoL;

	private readonly FlatSurfaceEndSubAlgo _algoR;

	public FlatSurfaceEndAlgo(double WelschCoeff)
	{
		_algoL = new FlatSurfaceEndSubAlgoL(WelschCoeff);
		_algoR = new FlatSurfaceEndSubAlgoR(WelschCoeff);
	}

	public AlgoType3IO Process(List<Vertex2F> input, FlatSurfaceEndParam param)
	{
		if (input == null)
		{
			throw new ArgumentNullException();
		}
		_listSorter.Sort(input);
		return (param.IsSurfaceAtTheLeft ? _algoL : _algoR).Process(input, param);
	}
}
