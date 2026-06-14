using Prizma.Base;

namespace SensorPositioner2.Core;

internal class LeftCornerAlgo : AlgoType1
{
	private readonly ListSorter _listSorter = new ListSorter();

	private readonly FarthestPointLocatorType3 _farthestPointLocator = new FarthestPointLocatorType3();

	private readonly PointValidatorType1 _pointValidator = new PointValidatorType1();

	private readonly LineEdgeLocator _leftLineEdgeLocator = new LineEdgeLocator();

	private readonly LineEdgeLocator _rightLineEdgeLocator = new LineEdgeLocator();

	private readonly PointLineProjectionLocator _leftPointProjection = new PointLineProjectionLocator();

	private readonly PointLineProjectionLocator _rightPointProjection = new PointLineProjectionLocator();

	private readonly LocationChooserType1 _locationChooser = new LocationChooserType1();

	private readonly HeightLocator _heightLocator = new HeightLocator();

	private readonly LineEdgeSegmentSearcher _leftSegmentSearcher;

	private readonly LineEdgeSegmentSearcher _rightSegmentSearcher;

	private readonly LineApproximator _leftLineApproximator;

	private readonly LineApproximator _rightLineApproximator;

	private LeftCornerParam _param;

	public LeftCornerAlgo(double WelschCoeff)
	{
		_leftSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_rightSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_leftLineApproximator = new LineApproximator(WelschCoeff);
		_rightLineApproximator = new LineApproximator(WelschCoeff);
	}

	protected override void initialize(BaseParam param, ProcessingState state)
	{
		_param = (LeftCornerParam)param;
		_result.LocationType = _param.LocationType;
	}

	protected override bool step1()
	{
		_listSorter.Sort(_input);
		return true;
	}

	protected override bool step2()
	{
		return _leftSegmentSearcher.Search(new ForwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
	}

	protected override bool step3()
	{
		return _rightSegmentSearcher.Search(new BackwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
	}

	protected override bool step4()
	{
		return _farthestPointLocator.Locate(_param.SegmentSize, _param.SegmentThreshold, _input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line);
	}

	protected override bool step5()
	{
		if (_pointValidator.Validate(_input, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _farthestPointLocator.Point))
		{
			_result.AccumMax = _farthestPointLocator.Point;
			return true;
		}
		return false;
	}

	protected override bool step6()
	{
		BackwardListExtractor listExtractor = new BackwardListExtractor(_input, checked(_farthestPointLocator.Index + 1));
		if (_leftLineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.LeftBaseLine = _leftLineApproximator.Line;
			return true;
		}
		return false;
	}

	protected override bool step7()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, _farthestPointLocator.Index);
		if (_rightLineApproximator.Approximate(listExtractor, _rightSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.RightBaseLine = _rightLineApproximator.Line;
			return true;
		}
		return false;
	}

	protected override bool step8()
	{
		checked
		{
			if (_leftLineEdgeLocator.Locate1(new BackwardListExtractor(_input, _farthestPointLocator.Index), _leftLineApproximator.Line, _param.MinGroupSize, _param.Threshold))
			{
				int num = _leftLineEdgeLocator.Index + 1;
				int maxCount = _farthestPointLocator.Index - num;
				_leftLineEdgeLocator.Locate2(new ForwardListExtractor(_input, num, maxCount), _leftLineApproximator.Line, _param.MinGroupSize, _param.Threshold);
				return true;
			}
			return false;
		}
	}

	protected override bool step9()
	{
		if (_rightLineEdgeLocator.Locate1(new ForwardListExtractor(_input, _farthestPointLocator.Index), _rightLineApproximator.Line, _param.MinGroupSize, _param.Threshold))
		{
			int index = _rightLineEdgeLocator.Index;
			int maxCount = checked(index - _farthestPointLocator.Index);
			_rightLineEdgeLocator.Locate2(new BackwardListExtractor(_input, index, maxCount), _rightLineApproximator.Line, _param.MinGroupSize, _param.Threshold);
			return true;
		}
		return false;
	}

	protected override bool step10()
	{
		_leftPointProjection.Locate(_input[_leftLineEdgeLocator.Index], _leftLineApproximator.Line);
		_result.LeftPoint = _leftPointProjection.Point;
		_rightPointProjection.Locate(_input[_rightLineEdgeLocator.Index], _rightLineApproximator.Line);
		_result.RightPoint = _rightPointProjection.Point;
		return _leftPointProjection.Point.Distance2To(_rightPointProjection.Point) >= _param.MinWidth * _param.MinWidth;
	}

	protected override bool step11()
	{
		_result.Point = _locationChooser.Choose(_leftPointProjection.Point, _rightPointProjection.Point, _param.LocationType);
		return _result.Point.IsValid;
	}

	protected override void failStep()
	{
		if (_param.FallbackHeightEnabled && _heightLocator.Locate(_input, _param.NumOfPointsToAverageOut, searchMin: true))
		{
			_result.Point = new Vertex2F(_heightLocator.Height, double.NaN);
		}
	}
}
