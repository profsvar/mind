using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class DepthAnalyzerAlgoSurface : DepthAnalyzerAlgoBase
{
	public DepthAnalyzerAlgoSurface(double WelschCoeff)
		: base(WelschCoeff)
	{
	}

	protected override bool DoProcess()
	{
		if (!Sort())
		{
			return false;
		}
		if (SearchLeftSegment() && SearchRightSegment() && LocateFarthestPoint() && ValidatePoint() && ApproximateLeftLine() && ApproximateRightLine() && ValidateLines() && CalcDistanceToBaseLines() && CalcAvgBaseLineAngle() && LocateLeftEdge() && LocateRightEdge() && ValidateEdges())
		{
			SetIsAtCenter();
			return CalculateTargetByEdges();
		}
		AlgoType2IO result = _result;
		Line leftBaseLine = (_result.RightBaseLine = null);
		result.LeftBaseLine = leftBaseLine;
		_result.DistanceToBaseLines = double.NaN;
		if (ApproximateByLine())
		{
			return CalculateTargetByLine();
		}
		return false;
	}

	private bool ValidatePoint()
	{
		return _leftSegmentSearcher.Index < _rightSegmentSearcher.Index;
	}

	private bool CalculateTargetByEdges()
	{
		double x = _leftPointProjection.Point.X;
		double x2 = _rightPointProjection.Point.X;
		_result.Point = new Vertex2F(0.5 * (x + x2) - _param.WeldingTorchGap, double.NaN);
		return true;
	}

	private bool ApproximateByLine()
	{
		ForwardListExtractor listExtractor = new ForwardListExtractor(_input);
		return _lineApproximator.Approximate(listExtractor);
	}

	private bool CalculateTargetByLine()
	{
		Vertex2F localLink = _coordinateConverter.LocalLink;
		double y = (DoubleHelper.IsNumber(localLink.Y) ? localLink.Y : 0.0);
		double x = _lineApproximator.Line.GetX(y);
		_result.Point = new Vertex2F(x - _param.WeldingTorchGap, double.NaN);
		_result.DistanceToBaseLines = _lineToOrigin.Calculate(_lineApproximator.Line);
		return true;
	}
}
