using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class JointTypeVAlgo
{
	private readonly ListSorter _listSorter;

	private readonly LineEdgeSegmentSearcher _leftSegmentSearcher;

	private readonly LineApproximator _leftLineApproximator;

	private readonly LineEdgeLocator _leftLineEdgeLocator;

	private readonly LineEdgeSegmentSearcher _rightSegmentSearcher;

	private readonly LineApproximator _rightLineApproximator;

	private readonly LineEdgeLocator _rightLineEdgeLocator;

	private readonly FarthestPointLocatorType3 _farthestPointLocator;

	private readonly AngleValidator _angleValidator;

	private readonly HeightLocator _heightLocator;

	private List<Vertex2F> _input;

	private JointTypeVParam _param;

	private double _weldingWireDiameter;

	private AlgoType7IO _result;

	private List<Vertex2F> _bottomPoints;

	public JointTypeVAlgo(double WelschCoeff)
	{
		_listSorter = new ListSorter();
		_leftSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_leftLineApproximator = new LineApproximator(WelschCoeff);
		_leftLineEdgeLocator = new LineEdgeLocator();
		_rightSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_rightLineApproximator = new LineApproximator(WelschCoeff);
		_rightLineEdgeLocator = new LineEdgeLocator();
		_farthestPointLocator = new FarthestPointLocatorType3();
		_angleValidator = new AngleValidator();
		_heightLocator = new HeightLocator();
	}

	public AlgoType7IO Process(List<Vertex2F> input, JointTypeVParam param, double weldingWireDiameter)
	{
		_input = input ?? throw new ArgumentNullException();
		_param = param;
		_weldingWireDiameter = weldingWireDiameter;
		_result = new AlgoType7IO();
		_result.Success = Sort() && SegmentSearchBaseLines() && LocateFarthestPoint() && ApproximateBaseLines() && ValidateBaseLines() && LocateBaseLineEdges() && SegmentSearchSideLines() && ApproximateSideLines() && ValidateSideLines() && LocateBottomPoints() && LocateBottomLine() && CalculateTarget();
		return _result;
	}

	private bool Sort()
	{
		_listSorter.Sort(_input);
		return true;
	}

	private bool SegmentSearchBaseLines()
	{
		bool num = _leftSegmentSearcher.Search(new ForwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
		bool flag = _rightSegmentSearcher.Search(new BackwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
		return num && flag;
	}

	private bool LocateFarthestPoint()
	{
		return _farthestPointLocator.Locate(_param.SegmentSize, _param.SegmentThreshold, _input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line);
	}

	private bool ApproximateBaseLines()
	{
		IListExtractor listExtractor = new BackwardListExtractor(_input, checked(_farthestPointLocator.Index + 1));
		bool num = _leftLineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold);
		listExtractor = new ForwardListExtractor(_input, _farthestPointLocator.Index);
		bool flag = _rightLineApproximator.Approximate(listExtractor, _rightSegmentSearcher.Line, _param.SegmentThreshold);
		return num && flag;
	}

	private bool ValidateBaseLines()
	{
		double limit = 10.0;
		bool num = _angleValidator.ValidateMax(_leftLineApproximator.Line.Direction, Vertex2F.UnitY, limit);
		bool flag = _angleValidator.ValidateMax(_rightLineApproximator.Line.Direction, Vertex2F.UnitY, limit);
		if (num)
		{
			_result.LeftBaseLine = _leftLineApproximator.Line;
		}
		if (flag)
		{
			_result.RightBaseLine = _rightLineApproximator.Line;
		}
		return num && flag;
	}

	private bool LocateBaseLineEdges()
	{
		bool num = _leftLineEdgeLocator.Locate1(new BackwardListExtractor(_input, _farthestPointLocator.Index), _result.LeftBaseLine, _param.MinGroupSize, _param.Threshold);
		bool flag = _rightLineEdgeLocator.Locate1(new ForwardListExtractor(_input, _farthestPointLocator.Index), _result.RightBaseLine, _param.MinGroupSize, _param.Threshold);
		return num && flag;
	}

	private bool SegmentSearchSideLines()
	{
		int num = checked(_rightLineEdgeLocator.Index - _leftLineEdgeLocator.Index);
		if (num < 0)
		{
			return false;
		}
		IListExtractor listExtractor = new ForwardListExtractor(_input, _leftLineEdgeLocator.Index, num);
		bool num2 = _leftSegmentSearcher.SearchBothEnds(listExtractor, _param.SegmentSize, _param.SegmentThreshold);
		listExtractor = new BackwardListExtractor(_input, _rightLineEdgeLocator.Index, num);
		bool flag = _rightSegmentSearcher.SearchBothEnds(listExtractor, _param.SegmentSize, _param.SegmentThreshold);
		return num2 && flag;
	}

	private bool ApproximateSideLines()
	{
		IListExtractor listExtractor = new BackwardListExtractor(_input, checked(_rightLineEdgeLocator.Index + 1));
		bool num = _leftLineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold);
		listExtractor = new ForwardListExtractor(_input, _leftLineEdgeLocator.Index);
		bool flag = _rightLineApproximator.Approximate(listExtractor, _rightSegmentSearcher.Line, _param.SegmentThreshold);
		return num && flag;
	}

	private bool ValidateSideLines()
	{
		double limitMin = 15.0;
		Vertex2F vb = _result.LeftBaseLine.Direction;
		if (vb.Y < 0.0)
		{
			vb = vb.Negate();
		}
		Vertex2F vertex2F = _leftLineApproximator.Line.Direction;
		if (vb.Normalize().CrossProduct(vertex2F.Normalize()) > 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		if (_angleValidator.ValidateMinMax(vertex2F, vb, limitMin, 90.0))
		{
			_result.LeftSidewallRay = vertex2F;
			Line.LinesIntersect(_leftLineApproximator.Line, _result.LeftBaseLine, out var x, out var y);
			_result.TopLeftPoint = new Vertex2F(x, y);
		}
		vb = _result.RightBaseLine.Direction;
		if (vb.Y > 0.0)
		{
			vb = vb.Negate();
		}
		vertex2F = _rightLineApproximator.Line.Direction;
		if (vb.Normalize().CrossProduct(vertex2F.Normalize()) < 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		if (_angleValidator.ValidateMinMax(vb, vertex2F, limitMin, 90.0))
		{
			_result.RightSidewallRay = vertex2F;
			Line.LinesIntersect(_rightLineApproximator.Line, _result.RightBaseLine, out var x2, out var y2);
			_result.TopRightPoint = new Vertex2F(x2, y2);
		}
		if (_result.TopLeftPoint.IsValid)
		{
			return _result.TopRightPoint.IsValid;
		}
		return false;
	}

	private bool LocateBottomPoints()
	{
		IEnumerable<Vertex2F> input = _input;
		Line leftBaseLine = _result.LeftBaseLine;
		input = leftBaseLine.SplitPoints(input, leftBaseLine.Direction.Y < 0.0);
		Line rightBaseLine = _result.RightBaseLine;
		input = rightBaseLine.SplitPoints(input, rightBaseLine.Direction.Y < 0.0);
		leftBaseLine = _leftLineApproximator.Line;
		input = leftBaseLine.SplitPoints(input, leftBaseLine.Direction.X > 0.0);
		rightBaseLine = _rightLineApproximator.Line;
		input = rightBaseLine.SplitPoints(input, rightBaseLine.Direction.X < 0.0);
		double segmentThreshold = _param.SegmentThreshold;
		_bottomPoints = new List<Vertex2F>();
		foreach (Vertex2F item in input)
		{
			if (leftBaseLine.GetDistance(item) > segmentThreshold && rightBaseLine.GetDistance(item) > segmentThreshold)
			{
				_bottomPoints.Add(item);
			}
		}
		return true;
	}

	private bool LocateBottomLine()
	{
		double x;
		double y;
		double num;
		if (_bottomPoints.Count < 10)
		{
			Line.LinesIntersect(_leftLineApproximator.Line, _rightLineApproximator.Line, out x, out y);
			if (!DoubleHelper.IsNumber(x) || !DoubleHelper.IsNumber(y))
			{
				return false;
			}
			num = x;
		}
		else
		{
			if (!_heightLocator.Locate(_bottomPoints, int.MaxValue, searchMin: false))
			{
				return false;
			}
			num = _heightLocator.Height;
		}
		num -= _param.WeldingTorchGap;
		if (!(num >= _result.TopLeftPoint.X) || !(num >= _result.TopRightPoint.X))
		{
			return false;
		}
		Line lineTwo = new Line(Vertex2F.UnitY, new Vertex2F(num, 0.0));
		_result.Point = new Vertex2F(num, double.NaN);
		Line.LinesIntersect(_leftLineApproximator.Line, lineTwo, out x, out y);
		_result.BottomLeftPoint = new Vertex2F(x, y);
		Line.LinesIntersect(_rightLineApproximator.Line, lineTwo, out x, out y);
		_result.BottomRightPoint = new Vertex2F(x, y);
		if (_result.BottomLeftPoint.IsValid)
		{
			return _result.BottomRightPoint.IsValid;
		}
		return false;
	}

	private bool CalculateTarget()
	{
		double num = Math.Abs(_result.LeftSidewallRay.Normalize().X);
		double num2 = Math.Abs(_result.RightSidewallRay.Normalize().X);
		Vertex2F vertex2F = _result.BottomRightPoint.Sub(_result.BottomLeftPoint);
		double distanceToZero = vertex2F.DistanceToZero;
		double num3 = (_param.LeftEdgeGap + 0.5 * _weldingWireDiameter) / num;
		double num4 = (_param.RightEdgeGap + 0.5 * _weldingWireDiameter) / num2;
		vertex2F = ((distanceToZero > 1E-06) ? vertex2F.Normalize() : Vertex2F.UnitY);
		if (distanceToZero < num3 + num4)
		{
			double factor = distanceToZero * num3 / (num3 + num4);
			_result.Point = _result.BottomLeftPoint.Add(vertex2F.Scale(factor));
			_result.LeftWeldablePosition = _result.Point;
			_result.RightWeldablePosition = _result.Point;
			_result.WeldableWidth = 0.0;
		}
		else
		{
			_result.LeftWeldablePosition = _result.BottomLeftPoint.Add(vertex2F.Scale(num3));
			_result.RightWeldablePosition = _result.BottomRightPoint.Sub(vertex2F.Scale(num4));
			_result.Point = _result.LeftWeldablePosition.Add(_result.RightWeldablePosition).Scale(0.5);
			_result.WeldableWidth = distanceToZero - num3 - num4;
		}
		_result.TotalWidth = distanceToZero;
		return _result.Point.IsValid;
	}
}
