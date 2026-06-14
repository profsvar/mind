using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class JointProjectionAlgo : AlgoType1
{
	private readonly ListSorter _listSorter = new ListSorter();

	private readonly FarthestPointLocatorType2 _farthestPointLocator2 = new FarthestPointLocatorType2();

	private readonly FarthestPointLocatorType3 _farthestPointLocator3 = new FarthestPointLocatorType3();

	private readonly PointValidatorType1 _pointValidator = new PointValidatorType1();

	private readonly LineEdgeLocator _leftLineEdgeLocator = new LineEdgeLocator();

	private readonly LineEdgeLocator _rightLineEdgeLocator = new LineEdgeLocator();

	private readonly PointLineProjectionLocator _leftPointProjection = new PointLineProjectionLocator();

	private readonly PointLineProjectionLocator _rightPointProjection = new PointLineProjectionLocator();

	private readonly LocationChooserType2 _locationChooser = new LocationChooserType2();

	private readonly LineEdgeSegmentSearcher _leftSegmentSearcher;

	private readonly LineEdgeSegmentSearcher _rightSegmentSearcher;

	private readonly LineApproximator _leftLineApproximator;

	private readonly LineApproximator _rightLineApproximator;

	private JointProjectionParam _param;

	private IFarthestPointLocator _currentFarthestPointLocator;

	private bool _isSegmentsClose;

	public JointProjectionAlgo(double WelschCoeff)
	{
		_leftSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_rightSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_leftLineApproximator = new LineApproximator(WelschCoeff);
		_rightLineApproximator = new LineApproximator(WelschCoeff);
	}

	protected override void initialize(BaseParam param, ProcessingState state)
	{
		_param = (JointProjectionParam)param;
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
		_isSegmentsClose = checked(Math.Abs(_leftSegmentSearcher.Index - _rightSegmentSearcher.Index) <= 2 * _param.SegmentSize);
		if (_isSegmentsClose)
		{
			_currentFarthestPointLocator = _farthestPointLocator2;
			_farthestPointLocator2.Locate(_input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index);
			return true;
		}
		if (_leftSegmentSearcher.Index < _rightSegmentSearcher.Index)
		{
			_currentFarthestPointLocator = _farthestPointLocator3;
			return _farthestPointLocator3.Locate(_param.SegmentSize, _param.SegmentThreshold, _input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line);
		}
		return false;
	}

	protected override bool step5()
	{
		if (_isSegmentsClose || _pointValidator.Validate(_input, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _currentFarthestPointLocator.Point))
		{
			_result.AccumMax = _currentFarthestPointLocator.Point;
			return true;
		}
		return false;
	}

	protected override bool step6()
	{
		BackwardListExtractor listExtractor = new BackwardListExtractor(_input, checked(_currentFarthestPointLocator.Index + 1));
		if (_leftLineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.LeftBaseLine = _leftLineApproximator.Line;
			return true;
		}
		return false;
	}

	protected override bool step7()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, _currentFarthestPointLocator.Index);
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
			if (_leftLineEdgeLocator.Locate1(new BackwardListExtractor(_input, _currentFarthestPointLocator.Index), _leftLineApproximator.Line, _param.MinGroupSize, _param.Threshold))
			{
				int num = _leftLineEdgeLocator.Index + 1;
				int num2 = _currentFarthestPointLocator.Index - num;
				if (_isSegmentsClose)
				{
					num2 += _param.SegmentSize;
				}
				_leftLineEdgeLocator.Locate2(new ForwardListExtractor(_input, num, num2), _leftLineApproximator.Line, _param.MinGroupSize, _param.Threshold);
				return true;
			}
			return false;
		}
	}

	protected override bool step9()
	{
		checked
		{
			if (_rightLineEdgeLocator.Locate1(new ForwardListExtractor(_input, _currentFarthestPointLocator.Index), _rightLineApproximator.Line, _param.MinGroupSize, _param.Threshold))
			{
				int index = _rightLineEdgeLocator.Index;
				int num = index - _currentFarthestPointLocator.Index;
				if (_isSegmentsClose)
				{
					num += _param.SegmentSize;
				}
				_rightLineEdgeLocator.Locate2(new BackwardListExtractor(_input, index, num), _rightLineApproximator.Line, _param.MinGroupSize, _param.Threshold);
				return true;
			}
			return false;
		}
	}

	protected override bool step10()
	{
		_leftPointProjection.Locate(_input[_leftLineEdgeLocator.Index], _leftLineApproximator.Line);
		_result.LeftPoint = _leftPointProjection.Point;
		_rightPointProjection.Locate(_input[_rightLineEdgeLocator.Index], _rightLineApproximator.Line);
		_result.RightPoint = _rightPointProjection.Point;
		return true;
	}

	protected override bool step11()
	{
		_locationChooser.Choose(_leftPointProjection.Point, _rightPointProjection.Point, _leftLineApproximator.Line, _rightLineApproximator.Line);
		Vertex2F point = _locationChooser.Point;
		if (Line.PointToLineDistance(_locationChooser.Line, point.X, point.Y) < _param.MinHeight)
		{
			return false;
		}
		_result.Point = point;
		return _result.Point.IsValid;
	}
}
