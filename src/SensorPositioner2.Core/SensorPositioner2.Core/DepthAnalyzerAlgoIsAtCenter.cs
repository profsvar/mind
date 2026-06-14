using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class DepthAnalyzerAlgoIsAtCenter
{
	private readonly BiggestGapLocator _biggestGapLocator = new BiggestGapLocator();

	private readonly LineEdgeLocator _lineEdgeLocator = new LineEdgeLocator();

	private readonly PointLineProjectionLocator _leftPointProjection = new PointLineProjectionLocator();

	private readonly PointLineProjectionLocator _rightPointProjection = new PointLineProjectionLocator();

	private readonly LineApproximator _lineApproximator;

	private List<Vertex2F> _input;

	private DepthAnalyzerParam _param;

	private LinkedSystemCoordinateConverter _coordinateConverter;

	private Line _leftBaseLine;

	private Line _rightBaseLine;

	public DepthAnalyzerAlgoIsAtCenter(double WelschCoeff)
	{
		_lineApproximator = new LineApproximator(WelschCoeff);
	}

	public bool Check(List<Vertex2F> input, DepthAnalyzerParam param, LinkedSystemCoordinateConverter coordinateConverter)
	{
		_input = input;
		_param = param;
		_coordinateConverter = coordinateConverter;
		if (LocateBiggestGap() && ApproximateLeftLine() && ApproximateRightLine() && ValidateLines() && LocateLeftEdge() && LocateRightEdge() && ValidateEdges())
		{
			return CheckIsAtCenter();
		}
		return false;
	}

	private bool LocateBiggestGap()
	{
		_biggestGapLocator.Locate(_input, 2.0 * _param.BottomSearchRadius);
		return _biggestGapLocator.IsFound;
	}

	private bool ApproximateLeftLine()
	{
		BackwardListExtractor listExtractor = new BackwardListExtractor(_input, _biggestGapLocator.Index);
		if (_lineApproximator.Approximate(listExtractor))
		{
			_leftBaseLine = _lineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool ApproximateRightLine()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input, _biggestGapLocator.Index);
		if (_lineApproximator.Approximate(listExtractor))
		{
			_rightBaseLine = _lineApproximator.Line;
			return true;
		}
		return false;
	}

	private bool ValidateLines()
	{
		Vertex2F vertex2F = _leftBaseLine.Direction.Normalize();
		Vertex2F v = _rightBaseLine.Direction.Normalize();
		return Math.Abs(vertex2F.DotProduct(v)) >= Math.Cos(_param.BaseLineAngleLimit * (Math.PI / 180.0));
	}

	private bool LocateLeftEdge()
	{
		checked
		{
			if (_lineEdgeLocator.Locate1(new BackwardListExtractor(_input, _biggestGapLocator.Index), _leftBaseLine, _param.MinGroupSize, _param.Threshold))
			{
				int num = _lineEdgeLocator.Index + 1;
				int maxCount = _biggestGapLocator.Index - num;
				_lineEdgeLocator.Locate2(new ForwardListExtractor(_input, num, maxCount), _leftBaseLine, _param.MinGroupSize, _param.Threshold);
				_leftPointProjection.Locate(_input[_lineEdgeLocator.Index], _leftBaseLine);
				return true;
			}
			return false;
		}
	}

	private bool LocateRightEdge()
	{
		if (_lineEdgeLocator.Locate1(new ForwardListExtractor(_input, _biggestGapLocator.Index), _rightBaseLine, _param.MinGroupSize, _param.Threshold))
		{
			int index = _lineEdgeLocator.Index;
			int maxCount = checked(index - _biggestGapLocator.Index);
			_lineEdgeLocator.Locate2(new BackwardListExtractor(_input, index, maxCount), _rightBaseLine, _param.MinGroupSize, _param.Threshold);
			_rightPointProjection.Locate(_input[_lineEdgeLocator.Index], _rightBaseLine);
			return true;
		}
		return false;
	}

	private bool ValidateEdges()
	{
		double x = _leftPointProjection.Point.X;
		double x2 = _rightPointProjection.Point.X;
		return Math.Abs(x - x2) <= _param.BaseLineEdgeLimit;
	}

	private bool CheckIsAtCenter()
	{
		Vertex2F localLink = _coordinateConverter.LocalLink;
		double num = 0.5 * (_leftPointProjection.Point.Y + _rightPointProjection.Point.Y);
		return Math.Abs(localLink.Y - num) <= _param.CentralZoneTolerance;
	}
}
