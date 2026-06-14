using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class JointWithSpaceAlgo : AlgoType1
{
	private readonly ListSorter _listSorter = new ListSorter();

	private readonly BiggestGapLocator _biggestGapLocator = new BiggestGapLocator();

	private readonly FarthestPointLocatorType3 _farthestPointLocator3 = new FarthestPointLocatorType3();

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

	private JointWithSpaceParam _param;

	private Vertex2F? _lastPoint;

	private int _leftLineEdgeLocatorIndex;

	private int _rightLineEdgeLocatorIndex;

	private bool _isSegmentsClose;

	private int LineApproximatorCount
	{
		get
		{
			if (_param.MaxSegments != 0)
			{
				return Math.Max(checked(_param.MaxSegments * _param.SegmentSize), 80);
			}
			return int.MaxValue;
		}
	}

	public JointWithSpaceAlgo(double WelschCoeff)
	{
		_leftSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_rightSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_leftLineApproximator = new LineApproximator(WelschCoeff);
		_rightLineApproximator = new LineApproximator(WelschCoeff);
	}

	protected override void initialize(BaseParam param, ProcessingState state)
	{
		_param = (JointWithSpaceParam)param;
		_result.LocationType = _param.LocationType;
		if (_param.LocalizedSearchEnabled && !state.StrategyTypeChanged && !state.ProfileTypeChanged)
		{
			Vertex2F? lastPoint = state.LastPoint;
			if (lastPoint.HasValue && lastPoint.GetValueOrDefault().IsValid)
			{
				_lastPoint = state.LastPoint;
			}
		}
		else
		{
			_lastPoint = null;
		}
	}

	protected override bool step1()
	{
		_listSorter.Sort(_input);
		_biggestGapLocator.Locate(_input, _param.MinInterval);
		if (_lastPoint.HasValue)
		{
			_result.LocalizedSearchLeftEdge = _lastPoint.Value.Y - _param.LocalizedSearchRange;
			_result.LocalizedSearchRightEdge = _lastPoint.Value.Y + _param.LocalizedSearchRange;
		}
		return true;
	}

	protected override bool step2()
	{
		if (_biggestGapLocator.IsFound)
		{
			if (step2a() && step3a() && step4a() && step5a() && step6ab() && step7ab() && step8ab())
			{
				return step9ab();
			}
			return false;
		}
		if (step2b() && step3b() && step4b() && step5b() && step6ab() && step7ab() && step8ab())
		{
			return step9ab();
		}
		return false;
	}

	private bool step2a()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, 0, _biggestGapLocator.Index);
		_leftSegmentSearcher.Search(listExtractor, _param.SegmentSize, _param.SegmentThreshold, _param.MaxSegments);
		return _leftSegmentSearcher.Line != null;
	}

	private bool step3a()
	{
		BackwardListExtractorOrdered listExtractor = new BackwardListExtractorOrdered(_input, _input.Count, checked(_input.Count - _biggestGapLocator.Index));
		_rightSegmentSearcher.Search(listExtractor, _param.SegmentSize, _param.SegmentThreshold, _param.MaxSegments);
		return _rightSegmentSearcher.Line != null;
	}

	private bool step4a()
	{
		return true;
	}

	private bool step5a()
	{
		_result.AccumMax = _biggestGapLocator.Middle;
		_leftLineEdgeLocatorIndex = _biggestGapLocator.Index;
		_rightLineEdgeLocatorIndex = _biggestGapLocator.Index;
		return true;
	}

	private bool step2b()
	{
		int? num = null;
		if (_lastPoint.HasValue)
		{
			int num2 = _input.FindIndex((Vertex2F v) => v.Y >= _result.LocalizedSearchLeftEdge);
			num = ((num2 < 0) ? _input.Count : num2);
		}
		return _leftSegmentSearcher.Search(new ForwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold, _param.MaxSegments, checked(num + 1) ?? (-1));
	}

	private bool step3b()
	{
		int? num = null;
		checked
		{
			if (_lastPoint.HasValue)
			{
				int num2 = _input.FindIndex((Vertex2F v) => v.Y > _result.LocalizedSearchRightEdge);
				num = ((num2 < 0) ? (_input.Count - 1) : (num2 - 1));
			}
			int mandatoryCount = (num.HasValue ? (_input.Count - num.Value) : (-1));
			return _rightSegmentSearcher.Search(new BackwardListExtractorOrdered(_input), _param.SegmentSize, _param.SegmentThreshold, _param.MaxSegments, mandatoryCount);
		}
	}

	private bool step4b()
	{
		_isSegmentsClose = checked(Math.Abs(_leftSegmentSearcher.Index - _rightSegmentSearcher.Index) <= 2 * _param.SegmentSize);
		if (_isSegmentsClose)
		{
			return true;
		}
		if (_leftSegmentSearcher.Index < _rightSegmentSearcher.Index)
		{
			return _farthestPointLocator3.Locate(_param.SegmentSize, _param.SegmentThreshold, _input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line);
		}
		return false;
	}

	private bool step5b()
	{
		checked
		{
			if (_isSegmentsClose || _leftSegmentSearcher.Index < _rightSegmentSearcher.Index)
			{
				if (_isSegmentsClose)
				{
					_leftLineEdgeLocatorIndex = Math.Min(_leftSegmentSearcher.Index + _param.SegmentSize, _input.Count);
					_rightLineEdgeLocatorIndex = Math.Max(_rightSegmentSearcher.Index - _param.SegmentSize, 0);
				}
				else
				{
					_leftLineEdgeLocatorIndex = _farthestPointLocator3.Index;
					_rightLineEdgeLocatorIndex = _farthestPointLocator3.Index;
					_result.AccumMax = _farthestPointLocator3.Point;
				}
				return true;
			}
			return false;
		}
	}

	private bool step6ab()
	{
		BackwardListExtractor listExtractor = new BackwardListExtractor(_input, _leftLineEdgeLocatorIndex, LineApproximatorCount);
		if (_leftLineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.LeftBaseLine = _leftLineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool step7ab()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, _rightLineEdgeLocatorIndex, LineApproximatorCount);
		if (_rightLineApproximator.Approximate(listExtractor, _rightSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.RightBaseLine = _rightLineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool step8ab()
	{
		return _leftLineEdgeLocator.Locate1(new BackwardListExtractor(_input, _leftLineEdgeLocatorIndex), _leftLineApproximator.Line, _param.MinGroupSize, _param.Threshold);
	}

	private bool step9ab()
	{
		return _rightLineEdgeLocator.Locate1(new ForwardListExtractor(_input, _rightLineEdgeLocatorIndex), _rightLineApproximator.Line, _param.MinGroupSize, _param.Threshold);
	}

	protected override bool step10()
	{
		if (_biggestGapLocator.IsFound || _isSegmentsClose)
		{
			return true;
		}
		return _pointValidator.ValidateIsMajorityAboveBothLines(_input, _leftLineApproximator.Line, _rightLineApproximator.Line, _leftLineEdgeLocator.Index, _rightLineEdgeLocator.Index, _param.SegmentThreshold, _param.SegmentSize) != true;
	}

	protected override bool step11()
	{
		_leftPointProjection.Locate(_input[_leftLineEdgeLocator.Index], _leftLineApproximator.Line);
		_result.LeftPoint = _leftPointProjection.Point;
		_rightPointProjection.Locate(_input[_rightLineEdgeLocator.Index], _rightLineApproximator.Line);
		_result.RightPoint = _rightPointProjection.Point;
		return true;
	}

	protected override bool step12()
	{
		Vertex2F point = _locationChooser.Choose(_leftPointProjection.Point, _rightPointProjection.Point, _param.LocationType);
		if (_lastPoint.HasValue && (!(point.Y >= _result.LocalizedSearchLeftEdge) || !(point.Y <= _result.LocalizedSearchRightEdge)))
		{
			return false;
		}
		_result.Point = point;
		return point.IsValid;
	}

	protected override void failStep()
	{
		if (_param.FallbackHeightEnabled && _heightLocator.Locate(_input, _param.NumOfPointsToAverageOut, searchMin: true))
		{
			_result.Point = new Vertex2F(_heightLocator.Height, double.NaN);
		}
	}
}
