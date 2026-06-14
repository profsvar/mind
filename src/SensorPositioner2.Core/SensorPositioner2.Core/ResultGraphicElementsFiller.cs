using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ResultGraphicElementsFiller
{
	private readonly SensorRangeProvider _sensorRangeProvider;

	private readonly IResultType1GraphicElements _resultType1GraphicElements;

	private readonly IResultType2GraphicElements _resultType2GraphicElements;

	private readonly IResultType3GraphicElements _resultType3GraphicElements;

	private readonly IResultType5GraphicElements _resultType5GraphicElements;

	private readonly IResultType6GraphicElements _resultType6GraphicElements;

	private readonly IResultType7GraphicElements _resultType7GraphicElements;

	public ResultGraphicElementsFiller(IResultGraphicElementsFactory resultFactory, SensorRangeProvider sensorRangeProvider)
	{
		if (resultFactory == null || sensorRangeProvider == null)
		{
			throw new ArgumentNullException();
		}
		_sensorRangeProvider = sensorRangeProvider;
		_resultType1GraphicElements = resultFactory.CreateResultType1GraphicElements();
		_resultType2GraphicElements = resultFactory.CreateResultType2GraphicElements();
		_resultType3GraphicElements = resultFactory.CreateResultType3GraphicElements();
		_resultType5GraphicElements = resultFactory.CreateResultType5GraphicElements();
		_resultType6GraphicElements = resultFactory.CreateResultType6GraphicElements();
		_resultType7GraphicElements = resultFactory.CreateResultType7GraphicElements();
	}

	public IResultGraphicElementsPaintable GetResultGraphicElementsPaintable(IAlgoIO algoIO, bool debug)
	{
		return algoIO.Type switch
		{
			AlgoTypeIO.AlgoType1IO => FillType1((AlgoType1IO)algoIO, debug), 
			AlgoTypeIO.AlgoType2IO => FillType2((AlgoType2IO)algoIO, debug), 
			AlgoTypeIO.AlgoType3IO => FillType3((AlgoType3IO)algoIO, debug), 
			AlgoTypeIO.AlgoType5IO => FillType5((AlgoType5IO)algoIO, debug), 
			AlgoTypeIO.AlgoType6IO => FillType6((AlgoType6IO)algoIO, debug), 
			AlgoTypeIO.AlgoType7IO => FillType7((AlgoType7IO)algoIO, debug), 
			_ => null, 
		};
	}

	private IResultType1GraphicElements FillType1(AlgoType1IO algoIO, bool debug)
	{
		IResultType1GraphicElements resultType1GraphicElements = _resultType1GraphicElements;
		if (debug)
		{
			resultType1GraphicElements.LeftBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.LeftBaseLine);
			resultType1GraphicElements.RightBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.RightBaseLine);
			resultType1GraphicElements.LocalizedSearchLeftSegment = _sensorRangeProvider.GetHorizontal(algoIO.LocalizedSearchLeftEdge);
			resultType1GraphicElements.LocalizedSearchRightSegment = _sensorRangeProvider.GetHorizontal(algoIO.LocalizedSearchRightEdge);
			resultType1GraphicElements.LeftPoint = GetProtectedPoint(algoIO.LeftPoint);
			resultType1GraphicElements.RightPoint = GetProtectedPoint(algoIO.RightPoint);
			resultType1GraphicElements.MaxAccum = GetProtectedPoint(algoIO.AccumMax);
		}
		else
		{
			resultType1GraphicElements.LeftBaseLine = null;
			resultType1GraphicElements.RightBaseLine = null;
			resultType1GraphicElements.LocalizedSearchLeftSegment = null;
			resultType1GraphicElements.LocalizedSearchRightSegment = null;
			resultType1GraphicElements.LeftPoint = null;
			resultType1GraphicElements.RightPoint = null;
			resultType1GraphicElements.MaxAccum = null;
		}
		resultType1GraphicElements.Point = GetProtectedPoint(algoIO.Point);
		return resultType1GraphicElements;
	}

	private IResultType2GraphicElements FillType2(AlgoType2IO algoIO, bool debug)
	{
		IResultType2GraphicElements resultType2GraphicElements = _resultType2GraphicElements;
		if (debug)
		{
			resultType2GraphicElements.LeftBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.LeftBaseLine);
			resultType2GraphicElements.RightBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.RightBaseLine);
			resultType2GraphicElements.Bottom = new Segment2F(algoIO.BottomLeftPoint, algoIO.BottomRightPoint);
			resultType2GraphicElements.TopLeftPoint = GetProtectedPoint(algoIO.TopLeftPoint);
			resultType2GraphicElements.TopRightPoint = GetProtectedPoint(algoIO.TopRightPoint);
			resultType2GraphicElements.BottomLeftPoint = GetProtectedPoint(algoIO.LeftWeldablePosition);
			resultType2GraphicElements.BottomRightPoint = GetProtectedPoint(algoIO.RightWeldablePosition);
			Ray2F ray = new Ray2F(algoIO.TopLeftPoint, algoIO.LeftSidewallRay);
			resultType2GraphicElements.LeftSidewall = _sensorRangeProvider.GetRaySegment(ray);
			ray = new Ray2F(algoIO.TopRightPoint, algoIO.RightSidewallRay);
			resultType2GraphicElements.RightSidewall = _sensorRangeProvider.GetRaySegment(ray);
		}
		else
		{
			resultType2GraphicElements.LeftBaseLine = null;
			resultType2GraphicElements.RightBaseLine = null;
			resultType2GraphicElements.Bottom = null;
			resultType2GraphicElements.LeftSidewall = null;
			resultType2GraphicElements.RightSidewall = null;
			resultType2GraphicElements.TopLeftPoint = null;
			resultType2GraphicElements.TopRightPoint = null;
			resultType2GraphicElements.BottomLeftPoint = null;
			resultType2GraphicElements.BottomRightPoint = null;
		}
		resultType2GraphicElements.Point = GetProtectedPoint(algoIO.Point);
		return resultType2GraphicElements;
	}

	private IResultType3GraphicElements FillType3(AlgoType3IO algoIO, bool debug)
	{
		IResultType3GraphicElements resultType3GraphicElements = _resultType3GraphicElements;
		if (debug)
		{
			resultType3GraphicElements.BaseLine = _sensorRangeProvider.GetLineSegment(algoIO.BaseLine);
		}
		else
		{
			resultType3GraphicElements.BaseLine = null;
		}
		return resultType3GraphicElements;
	}

	private IResultType5GraphicElements FillType5(AlgoType5IO algoIO, bool debug)
	{
		IResultType5GraphicElements resultType5GraphicElements = _resultType5GraphicElements;
		if (debug)
		{
			resultType5GraphicElements.SmoothedPoints = algoIO.SmoothedPoints;
			resultType5GraphicElements.LeftBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.LeftBaseLine);
			resultType5GraphicElements.RightBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.RightBaseLine);
			Segment2F val = (resultType5GraphicElements.PeakLevelA = _sensorRangeProvider.GetVertical(algoIO.PeakLevel));
			resultType5GraphicElements.PeakLevelB = MirrorSegment(val);
			if (algoIO.IsTackWeld)
			{
				resultType5GraphicElements.LeftTackWeldEdge = GetProtectedPoint(algoIO.LeftTackWeldEdge);
				resultType5GraphicElements.RightTackWeldEdge = GetProtectedPoint(algoIO.RightTackWeldEdge);
			}
			else
			{
				resultType5GraphicElements.LeftTackWeldEdge = null;
				resultType5GraphicElements.RightTackWeldEdge = null;
			}
		}
		else
		{
			resultType5GraphicElements.SmoothedPoints = null;
			resultType5GraphicElements.LeftBaseLine = null;
			resultType5GraphicElements.RightBaseLine = null;
			resultType5GraphicElements.PeakLevelA = null;
			resultType5GraphicElements.PeakLevelB = null;
			resultType5GraphicElements.LeftTackWeldEdge = null;
			resultType5GraphicElements.RightTackWeldEdge = null;
		}
		resultType5GraphicElements.Point = GetProtectedPoint(algoIO.Point);
		return resultType5GraphicElements;
	}

	private IResultType6GraphicElements FillType6(AlgoType6IO algoIO, bool debug)
	{
		IResultType6GraphicElements resultType6GraphicElements = _resultType6GraphicElements;
		if (debug)
		{
			resultType6GraphicElements.LeftBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.LeftBaseLine);
			resultType6GraphicElements.RightBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.RightBaseLine);
		}
		else
		{
			resultType6GraphicElements.LeftBaseLine = null;
			resultType6GraphicElements.RightBaseLine = null;
		}
		resultType6GraphicElements.Point = GetProtectedPoint(algoIO.Point);
		return resultType6GraphicElements;
	}

	private IResultType7GraphicElements FillType7(AlgoType7IO algoIO, bool debug)
	{
		IResultType7GraphicElements resultType7GraphicElements = _resultType7GraphicElements;
		if (debug)
		{
			resultType7GraphicElements.LeftBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.LeftBaseLine);
			resultType7GraphicElements.RightBaseLine = _sensorRangeProvider.GetLineSegment(algoIO.RightBaseLine);
			resultType7GraphicElements.Bottom = new Segment2F(algoIO.BottomLeftPoint, algoIO.BottomRightPoint);
			resultType7GraphicElements.TopLeftPoint = GetProtectedPoint(algoIO.TopLeftPoint);
			resultType7GraphicElements.TopRightPoint = GetProtectedPoint(algoIO.TopRightPoint);
			resultType7GraphicElements.BottomLeftPoint = GetProtectedPoint(algoIO.LeftWeldablePosition);
			resultType7GraphicElements.BottomRightPoint = GetProtectedPoint(algoIO.RightWeldablePosition);
			Ray2F ray = new Ray2F(algoIO.TopLeftPoint, algoIO.LeftSidewallRay);
			resultType7GraphicElements.LeftSidewall = _sensorRangeProvider.GetRaySegment(ray);
			ray = new Ray2F(algoIO.TopRightPoint, algoIO.RightSidewallRay);
			resultType7GraphicElements.RightSidewall = _sensorRangeProvider.GetRaySegment(ray);
		}
		else
		{
			resultType7GraphicElements.LeftBaseLine = null;
			resultType7GraphicElements.RightBaseLine = null;
			resultType7GraphicElements.Bottom = null;
			resultType7GraphicElements.LeftSidewall = null;
			resultType7GraphicElements.RightSidewall = null;
			resultType7GraphicElements.TopLeftPoint = null;
			resultType7GraphicElements.TopRightPoint = null;
			resultType7GraphicElements.BottomLeftPoint = null;
			resultType7GraphicElements.BottomRightPoint = null;
		}
		resultType7GraphicElements.Point = GetProtectedPoint(algoIO.Point);
		return resultType7GraphicElements;
	}

	private static Vertex2F? GetProtectedPoint(Vertex2F val)
	{
		if (!val.IsValid)
		{
			return null;
		}
		return val;
	}

	private static Segment2F MirrorSegment(Segment2F val)
	{
		if (val == null)
		{
			return null;
		}
		Vertex2F a = new Vertex2F(0.0 - val.A.X, val.A.Y);
		Vertex2F b = new Vertex2F(0.0 - val.B.X, val.B.Y);
		return new Segment2F(a, b);
	}
}
