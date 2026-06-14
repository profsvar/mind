using System.Collections.Generic;
using System.Linq;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class DepthAnalyzerAlgoJoint : DepthAnalyzerAlgoBase
{
	private readonly PointValidatorType1 _pointValidator = new PointValidatorType1();

	private readonly SidewallLocator _leftSidewallLocator = new SidewallLocator();

	private readonly SidewallLocator _rightSidewallLocator = new SidewallLocator();

	private readonly LinesDivider _linesDivider = new LinesDivider();

	private readonly HeightLocator _heightLocator = new HeightLocator();

	private readonly AngleValidator _angleValidator = new AngleValidator();

	public DepthAnalyzerAlgoJoint(double WelschCoeff)
		: base(WelschCoeff)
	{
	}

	protected override bool DoProcess()
	{
		if (Sort() && SearchLeftSegment() && SearchRightSegment() && LocateFarthestPoint() && ValidatePoint() && ApproximateLeftLine() && ApproximateRightLine() && ValidateLines() && CalcDistanceToBaseLines() && CalcAvgBaseLineAngle() && LocateLeftEdge() && LocateRightEdge() && ValidateEdges() && SetIsAtCenter() && LocateSidewalls() && LocateBottomLine() && ClarifyLeftSidewall() && ClarifyRightSidewall())
		{
			return CalculateTarget();
		}
		return false;
	}

	private bool ValidatePoint()
	{
		return _pointValidator.Validate(_input, _leftSegmentSearcher.Line, _rightSegmentSearcher.Line, _leftSegmentSearcher.Index, _rightSegmentSearcher.Index, _farthestPointLocator.Point);
	}

	private bool LocateSidewalls()
	{
		if (_leftSidewallLocator.Locate(_result.LeftBaseLine, _leftPointProjection.Point, _param.LeftSidewallAngle) && _rightSidewallLocator.Locate(_result.RightBaseLine, _rightPointProjection.Point, 0.0 - _param.RightSidewallAngle))
		{
			Line sideLine = _leftSidewallLocator.SideLine;
			Line sideLine2 = _rightSidewallLocator.SideLine;
			if (sideLine.Direction.X < 0.0)
			{
				sideLine.InvertDirection();
			}
			if (sideLine2.Direction.X < 0.0)
			{
				sideLine2.InvertDirection();
			}
			return _linesDivider.Locate(sideLine, sideLine2, 0.5);
		}
		return false;
	}

	private bool LocateBottomLine()
	{
		IEnumerable<Vertex2F> pointsNearby = _linesDivider.Line.GetPointsNearby(_input, _param.BottomSearchRadius);
		Line leftBaseLine = _result.LeftBaseLine;
		pointsNearby = leftBaseLine.SplitPoints(pointsNearby, leftBaseLine.Direction.Y < 0.0);
		leftBaseLine = _result.RightBaseLine;
		pointsNearby = leftBaseLine.SplitPoints(pointsNearby, leftBaseLine.Direction.Y < 0.0);
		leftBaseLine = _leftSidewallLocator.SideLine;
		pointsNearby = leftBaseLine.SplitPoints(pointsNearby, leftBaseLine.Direction.X > 0.0);
		leftBaseLine = _rightSidewallLocator.SideLine;
		pointsNearby = leftBaseLine.SplitPoints(pointsNearby, leftBaseLine.Direction.X < 0.0);
		if (_heightLocator.Locate(pointsNearby.ToList(), int.MaxValue, searchMin: false))
		{
			double num = _heightLocator.Height - _param.WeldingTorchGap;
			double x = _leftPointProjection.Point.X;
			double x2 = _rightPointProjection.Point.X;
			if (num >= x && num >= x2)
			{
				_result.Depth = _heightLocator.Height - 0.5 * (x + x2);
				_result.BottomLine = new Line(new double[4] { 0.0, 1.0, num, 0.0 });
				_result.Point = new Vertex2F(num, double.NaN);
				return true;
			}
		}
		return false;
	}

	private bool ClarifyLeftSidewall()
	{
		double minHeight = _leftPointProjection.Point.X + _param.SegmentThreshold;
		double maxHeight = _heightLocator.Height - _param.SidewallDisregardZone;
		List<Vertex2F> list = _input.FindAll((Vertex2F v) => v.X >= minHeight && v.X <= maxHeight);
		list.Add(_leftPointProjection.Point);
		ForwardListExtractor listExtractor = new ForwardListExtractor(list);
		if (_lineApproximator.Approximate(listExtractor, _leftSidewallLocator.SideLine, _param.SidewallThreshold))
		{
			Line line = _lineApproximator.Line;
			Vertex2F direction = line.Direction;
			if (_angleValidator.ValidateMax(direction, _leftSidewallLocator.SideLine.Direction, _param.SidewallAngleTolerance))
			{
				Line leftBaseLine = _result.LeftBaseLine;
				_result.LeftSidewallRay = ((direction.X >= 0.0) ? direction : direction.Negate());
				_result.EffectiveLeftSidewallAngle = _leftSidewallLocator.CalcEffectiveAngle(leftBaseLine, line);
				Line.LinesIntersect(line, leftBaseLine, out var x, out var y);
				_result.TopLeftPoint = new Vertex2F(x, y);
				Line.LinesIntersect(line, _result.BottomLine, out x, out y);
				_result.BottomLeftPoint = new Vertex2F(x, y);
				return true;
			}
		}
		return false;
	}

	private bool ClarifyRightSidewall()
	{
		double minHeight = _rightPointProjection.Point.X + _param.SegmentThreshold;
		double maxHeight = _heightLocator.Height - _param.SidewallDisregardZone;
		List<Vertex2F> list = _input.FindAll((Vertex2F v) => v.X >= minHeight && v.X <= maxHeight);
		list.Add(_rightPointProjection.Point);
		ForwardListExtractor listExtractor = new ForwardListExtractor(list);
		if (_lineApproximator.Approximate(listExtractor, _rightSidewallLocator.SideLine, _param.SidewallThreshold))
		{
			Line line = _lineApproximator.Line;
			Vertex2F direction = line.Direction;
			if (_angleValidator.ValidateMax(direction, _rightSidewallLocator.SideLine.Direction, _param.SidewallAngleTolerance))
			{
				Line rightBaseLine = _result.RightBaseLine;
				_result.RightSidewallRay = ((direction.X >= 0.0) ? direction : direction.Negate());
				_result.EffectiveRightSidewallAngle = 0.0 - _rightSidewallLocator.CalcEffectiveAngle(rightBaseLine, line);
				Line.LinesIntersect(line, rightBaseLine, out var x, out var y);
				_result.TopRightPoint = new Vertex2F(x, y);
				Line.LinesIntersect(line, _result.BottomLine, out x, out y);
				_result.BottomRightPoint = new Vertex2F(x, y);
				return true;
			}
		}
		return false;
	}

	private bool CalculateTarget()
	{
		Vertex2F vertex2F = _result.BottomRightPoint.Sub(_result.BottomLeftPoint);
		double distanceToZero = vertex2F.DistanceToZero;
		double num = _param.LeftEdgeGap + 0.5 * _weldingWireDiameter;
		double num2 = _param.RightEdgeGap + 0.5 * _weldingWireDiameter;
		vertex2F = vertex2F.Normalize();
		if (distanceToZero < num + num2)
		{
			double factor = distanceToZero * num / (num + num2);
			_result.Point = _result.BottomLeftPoint.Add(vertex2F.Scale(factor));
			_result.LeftWeldablePosition = _result.Point;
			_result.RightWeldablePosition = _result.Point;
			_result.WeldableWidth = 0.0;
		}
		else
		{
			_result.LeftWeldablePosition = _result.BottomLeftPoint.Add(vertex2F.Scale(num));
			_result.RightWeldablePosition = _result.BottomRightPoint.Sub(vertex2F.Scale(num2));
			_result.Point = _result.LeftWeldablePosition.Add(_result.RightWeldablePosition).Scale(0.5);
			_result.WeldableWidth = distanceToZero - num - num2;
		}
		_result.TotalWidth = distanceToZero;
		_result.Depth = _heightLocator.Height - 0.5 * (_result.TopLeftPoint.X + _result.TopRightPoint.X);
		return true;
	}
}
