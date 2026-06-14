using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class FlatSurfaceEndSubAlgo
{
	private readonly LineToOriginCalculator _lineToOrigin = new LineToOriginCalculator();

	private readonly LineEdgeLocator _lineEdgeLocator = new LineEdgeLocator();

	private readonly PointLineProjectionLocator _pointProjection = new PointLineProjectionLocator();

	private readonly LineEdgeSegmentSearcher _segmentSearcher;

	private readonly LineApproximator _lineApproximator;

	protected List<Vertex2F> _input;

	private AlgoType3IO _result;

	private FlatSurfaceEndParam _param;

	private bool _haveSegmentIndex;

	public FlatSurfaceEndSubAlgo(double WelschCoeff)
	{
		_segmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_lineApproximator = new LineApproximator(WelschCoeff);
	}

	public AlgoType3IO Process(List<Vertex2F> input, FlatSurfaceEndParam param)
	{
		_input = input;
		_param = param;
		_result = new AlgoType3IO();
		_result.Success = step1() && step2() && step3() && step4() && step5();
		return _result;
	}

	protected abstract IListExtractor getListExtractor(bool edgeToCenter);

	protected abstract IListExtractor getListExtractorExcluseStart(bool edgeToCenter, int startIndex, int shift = 0);

	private bool step1()
	{
		IListExtractor listExtractor = getListExtractor(edgeToCenter: true);
		if (!(_haveSegmentIndex = _segmentSearcher.Search(listExtractor, _param.SegmentSize, _param.SegmentThreshold)))
		{
			return _segmentSearcher.Line != null;
		}
		return true;
	}

	private bool step2()
	{
		IListExtractor listExtractor = ((!_haveSegmentIndex) ? new ForwardListExtractor(_input) : getListExtractorExcluseStart(edgeToCenter: false, _segmentSearcher.Index));
		if (_lineApproximator.Approximate(listExtractor, _segmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.BaseLine = _lineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool step3()
	{
		_result.DistanceToBaseLine = _lineToOrigin.Calculate(_lineApproximator.Line);
		return true;
	}

	private bool step4()
	{
		IListExtractor listExtractor = ((!_haveSegmentIndex) ? getListExtractor(edgeToCenter: false) : getListExtractorExcluseStart(edgeToCenter: false, _segmentSearcher.Index, _param.SegmentSize));
		return _lineEdgeLocator.Locate3(listExtractor, _lineApproximator.Line, _param.MinGroupSize, _param.Threshold, _param.OutliersCount);
	}

	private bool step5()
	{
		_pointProjection.Locate(_input[_lineEdgeLocator.Index], _lineApproximator.Line);
		_result.Point = _pointProjection.Point;
		return true;
	}
}
