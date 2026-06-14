using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class DepthAnalyzerAlgoBase
{
	protected readonly ListSorter _listSorter = new ListSorter();

	protected readonly FarthestPointLocatorType3 _farthestPointLocator = new FarthestPointLocatorType3();

	protected readonly LineToOriginCalculator _lineToOrigin = new LineToOriginCalculator();

	protected readonly LineEdgeLocator _lineEdgeLocator = new LineEdgeLocator();

	protected readonly PointLineProjectionLocator _leftPointProjection = new PointLineProjectionLocator();

	protected readonly PointLineProjectionLocator _rightPointProjection = new PointLineProjectionLocator();

	protected readonly LineEdgeSegmentSearcher _leftSegmentSearcher;

	protected readonly LineEdgeSegmentSearcher _rightSegmentSearcher;

	protected readonly LineApproximator _lineApproximator;

	protected DepthAnalyzerParam _param;

	protected LinkedSystemCoordinateConverter _coordinateConverter;

	protected AlgoType2IO _result;

	protected List<Vertex2F> _input;

	protected double _weldingWireDiameter;

	public DepthAnalyzerAlgoBase(double WelschCoeff)
	{
		_leftSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_rightSegmentSearcher = new LineEdgeSegmentSearcher(WelschCoeff);
		_lineApproximator = new LineApproximator(WelschCoeff);
	}

	public virtual AlgoType2IO Process(List<Vertex2F> input, DepthAnalyzerParam param, LinkedSystemCoordinateConverter coordinateConverter, double weldingWireDiameter)
	{
		_input = input;
		_param = param;
		_coordinateConverter = coordinateConverter;
		_weldingWireDiameter = weldingWireDiameter;
		_result = new AlgoType2IO();
		_result.Success = DoProcess();
		return _result;
	}

	protected abstract bool DoProcess();

	protected virtual bool Sort()
	{
		_listSorter.Sort(_input);
		return true;
	}

	protected virtual bool SearchLeftSegment()
	{
		return _leftSegmentSearcher.Search(new ForwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
	}

	protected virtual bool SearchRightSegment()
	{
		return _rightSegmentSearcher.Search(new BackwardListExtractor(_input), _param.SegmentSize, _param.SegmentThreshold);
	}

	protected virtual bool LocateFarthestPoint()
	{
		return _farthestPointLocator.Locate(_param.SegmentSize, _param.SegmentThreshold, _input, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line);
	}

	protected virtual bool ApproximateLeftLine()
	{
		BackwardListExtractor listExtractor = new BackwardListExtractor(_input, checked(_farthestPointLocator.Index + 1));
		if (_lineApproximator.Approximate(listExtractor, _leftSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.LeftBaseLine = _lineApproximator.Line;
			return true;
		}
		return false;
	}

	protected virtual bool ApproximateRightLine()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, _farthestPointLocator.Index);
		if (_lineApproximator.Approximate(listExtractor, _rightSegmentSearcher.Line, _param.SegmentThreshold))
		{
			_result.RightBaseLine = _lineApproximator.Line;
			return true;
		}
		return false;
	}

	protected virtual bool ValidateLines()
	{
		Vertex2F vertex2F = _result.LeftBaseLine.Direction.Normalize();
		Vertex2F v = _result.RightBaseLine.Direction.Normalize();
		return Math.Abs(vertex2F.DotProduct(v)) >= Math.Cos(_param.BaseLineAngleLimit * (Math.PI / 180.0));
	}

	protected virtual bool CalcDistanceToBaseLines()
	{
		double num = _lineToOrigin.Calculate(_result.LeftBaseLine);
		double num2 = _lineToOrigin.Calculate(_result.RightBaseLine);
		_result.DistanceToBaseLines = 0.5 * (num + num2);
		return true;
	}

	protected virtual bool CalcAvgBaseLineAngle()
	{
		Vertex2F vertex2F = _result.LeftBaseLine.Direction.Normalize();
		Vertex2F v = _result.RightBaseLine.Direction.Normalize();
		if (vertex2F.Y < 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		if (v.Y < 0.0)
		{
			v = v.Negate();
		}
		double num = Math.Acos(vertex2F.Add(v).Normalize().X);
		_result.AvgBaseLineAngle = num * (180.0 / Math.PI) - 90.0;
		return true;
	}

	protected virtual bool LocateLeftEdge()
	{
		checked
		{
			if (_lineEdgeLocator.Locate1(new BackwardListExtractor(_input, _farthestPointLocator.Index), _result.LeftBaseLine, _param.MinGroupSize, _param.Threshold))
			{
				int num = _lineEdgeLocator.Index + 1;
				int maxCount = _farthestPointLocator.Index - num;
				_lineEdgeLocator.Locate2(new ForwardListExtractor(_input, num, maxCount), _result.LeftBaseLine, _param.MinGroupSize, _param.Threshold);
				_leftPointProjection.Locate(_input[_lineEdgeLocator.Index], _result.LeftBaseLine);
				return true;
			}
			return false;
		}
	}

	protected virtual bool LocateRightEdge()
	{
		if (_lineEdgeLocator.Locate1(new ForwardListExtractor(_input, _farthestPointLocator.Index), _result.RightBaseLine, _param.MinGroupSize, _param.Threshold))
		{
			int index = _lineEdgeLocator.Index;
			int maxCount = checked(index - _farthestPointLocator.Index);
			_lineEdgeLocator.Locate2(new BackwardListExtractor(_input, index, maxCount), _result.RightBaseLine, _param.MinGroupSize, _param.Threshold);
			_rightPointProjection.Locate(_input[_lineEdgeLocator.Index], _result.RightBaseLine);
			return true;
		}
		return false;
	}

	protected virtual bool ValidateEdges()
	{
		double x = _leftPointProjection.Point.X;
		double x2 = _rightPointProjection.Point.X;
		return Math.Abs(x - x2) <= _param.BaseLineEdgeLimit;
	}

	protected virtual bool SetIsAtCenter()
	{
		Vertex2F localLink = _coordinateConverter.LocalLink;
		double num = 0.5 * (_leftPointProjection.Point.Y + _rightPointProjection.Point.Y);
		_result.IsAtCenter = Math.Abs(localLink.Y - num) <= _param.CentralZoneTolerance;
		return true;
	}
}
