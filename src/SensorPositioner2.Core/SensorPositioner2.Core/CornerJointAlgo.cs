using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class CornerJointAlgo
{
	private readonly ListSorter _listSorter;

	private readonly FarthestPointLocatorType2 _pointLocator;

	private readonly AngleValidator _angleValidator;

	private readonly LineEdgeSegmentSearcher _leftSegmentSearcher;

	private readonly LineEdgeSegmentSearcher _rightSegmentSearcher;

	private readonly LineApproximator _leftLineApproximator;

	private readonly LineApproximator _rightLineApproximator;

	private readonly PositionCorrector _positionCorrector;

	private List<Vertex2F> _input;

	private CornerJointParam _param;

	private AlgoType6IO _result;

	public CornerJointAlgo(double WelschCoeff)
	{
		_listSorter = new ListSorter();
		_pointLocator = new FarthestPointLocatorType2();
		_angleValidator = new AngleValidator();
		_positionCorrector = new PositionCorrector();
		_leftSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_rightSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_leftLineApproximator = new LineApproximator(WelschCoeff);
		_rightLineApproximator = new LineApproximator(WelschCoeff);
	}

	public AlgoType6IO Process(List<Vertex2F> input, CornerJointParam param)
	{
		_input = input ?? throw new ArgumentNullException();
		_param = param;
		_result = new AlgoType6IO();
		_result.Success = step1() && step2() && step3() && step4() && step5() && step6() && step7() && step8();
		return _result;
	}

	private bool step1()
	{
		_listSorter.Sort(_input);
		return true;
	}

	private bool step2()
	{
		return _leftSegmentSearcher.Search(new ForwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
	}

	private bool step3()
	{
		return _rightSegmentSearcher.Search(new BackwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
	}

	private bool step4()
	{
		if (checked(_leftSegmentSearcher.Index - _rightSegmentSearcher.Index > 2 * _param.SegmentSize))
		{
			return false;
		}
		_pointLocator.Locate(_input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index);
		return true;
	}

	private bool step5()
	{
		BackwardListExtractor listExtractor = new BackwardListExtractor(_input, checked(_pointLocator.Index + 1));
		if (_leftLineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.LeftBaseLine = _leftLineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool step6()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, _pointLocator.Index);
		if (_rightLineApproximator.Approximate(listExtractor, _rightSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.RightBaseLine = _rightLineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool step7()
	{
		Vertex2F vb = _leftLineApproximator.Line.Direction;
		Vertex2F va = _rightLineApproximator.Line.Direction;
		if (vb.Y > 0.0)
		{
			vb = vb.Negate();
		}
		if (va.Y < 0.0)
		{
			va = va.Negate();
		}
		double limitMin = Math.Max(_param.NominalAngle - _param.AngleTolerance, 0.0);
		double limitMax = Math.Min(_param.NominalAngle + _param.AngleTolerance, 360.0);
		return _angleValidator.ValidateMinMax360(va, vb, limitMin, limitMax);
	}

	private bool step8()
	{
		if (_positionCorrector.Correct(_leftLineApproximator.Line, _rightLineApproximator.Line, _param.LeftBaseLineGap, _param.RightBaseLineGap))
		{
			_result.Point = _positionCorrector.Position;
			return true;
		}
		return false;
	}
}
