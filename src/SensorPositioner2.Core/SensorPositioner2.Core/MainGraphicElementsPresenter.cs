using System;
using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MainGraphicElementsPresenter
{
	private class WidthLimit
	{
		public double Value { get; set; }

		public Segment2F Segment { get; set; }

		public WidthLimit()
		{
			Value = double.NaN;
		}
	}

	private readonly IGraphicElementsView _view;

	private readonly SensorRangeProvider _sensorRangeProvider;

	private readonly ResultGraphicElementsFiller _resultFiller;

	private readonly WidthLimit _minWidthLimit;

	private readonly WidthLimit _maxWidthLimit;

	private Result _result;

	private bool _isEnabled;

	private bool _debug;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled != value)
			{
				_isEnabled = value;
				if (value)
				{
					_view.Repaint();
				}
			}
		}
	}

	public MainGraphicElementsPresenter(IGraphicElementsView view, IResultGraphicElementsFactory resultFactory)
	{
		if (view == null || resultFactory == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_sensorRangeProvider = new SensorRangeProvider();
		_resultFiller = new ResultGraphicElementsFiller(resultFactory, _sensorRangeProvider);
		_minWidthLimit = new WidthLimit();
		_maxWidthLimit = new WidthLimit();
	}

	public void SetSensorRange(SensorRange val)
	{
		_sensorRangeProvider.UpdateSensorRange(val);
		_view.SetSensorRange(_sensorRangeProvider.RangeBounds);
		if (_sensorRangeProvider.TryGetMinBoundingRectangle(out var rectangle))
		{
			_view.SetVirtualScreen(rectangle);
		}
		SetMinWidthLimit(_minWidthLimit.Value);
		SetMaxWidthLimit(_maxWidthLimit.Value);
		SetResult(_result);
	}

	public void SetMinWidthLimit(double val)
	{
		_minWidthLimit.Value = val;
		Segment2F segment2F = (_debug ? _sensorRangeProvider.GetHorizontal(val) : null);
		if (_minWidthLimit.Segment != segment2F)
		{
			_view.SetMinWidthLimit(segment2F);
			_minWidthLimit.Segment = segment2F;
		}
	}

	public void SetMaxWidthLimit(double val)
	{
		_maxWidthLimit.Value = val;
		Segment2F segment2F = (_debug ? _sensorRangeProvider.GetHorizontal(val) : null);
		if (_maxWidthLimit.Segment != segment2F)
		{
			_view.SetMaxWidthLimit(segment2F);
			_maxWidthLimit.Segment = segment2F;
		}
	}

	public void UpdateDiscreteOutputTarget(Vertex2F target, Vertex2F vectorA, Vertex2F vectorB)
	{
		if (!target.IsValid)
		{
			_view.SetTarget(null, null);
			return;
		}
		Vertex2F vertex2F = target.Add(vectorA);
		Vertex2F vertex2F2 = target.Add(vectorB);
		Vertex2F vertex2F3 = target.Sub(vectorA);
		Vertex2F vertex2F4 = target.Sub(vectorB);
		Segment2F[] zone = new Segment2F[4]
		{
			new Segment2F(vertex2F, vertex2F2),
			new Segment2F(vertex2F2, vertex2F3),
			new Segment2F(vertex2F3, vertex2F4),
			new Segment2F(vertex2F4, vertex2F)
		};
		_view.SetTarget(target, zone);
	}

	public void UpdateTarget(Vertex2F target, Vertex2F vectorX, Vertex2F vectorY)
	{
		Line lineSafe = GetLineSafe(vectorX, target);
		Line lineSafe2 = GetLineSafe(vectorY, target);
		if (!_sensorRangeProvider.TryIntersectWithLine(lineSafe, out var segment))
		{
			segment = null;
		}
		if (!_sensorRangeProvider.TryIntersectWithLine(lineSafe2, out var segment2))
		{
			segment2 = null;
		}
		_view.SetWeldingTorchPosition(segment, segment2);
	}

	private static Line GetLineSafe(Vertex2F dirVector, Vertex2F point)
	{
		if (dirVector.X == 0.0)
		{
			return new Line(point.X, 0.0, point.X, dirVector.Y);
		}
		if (dirVector.Y == 0.0)
		{
			return new Line(0.0, point.Y, dirVector.X, point.Y);
		}
		return new Line(dirVector, point);
	}

	public void SetDebug(bool val)
	{
		if (_debug != val)
		{
			_debug = val;
			SetMinWidthLimit(_minWidthLimit.Value);
			SetMaxWidthLimit(_maxWidthLimit.Value);
			SetResult(_result);
		}
	}

	public void SetResult(Result val)
	{
		if (_result != val)
		{
			_result?.SharedDispose();
			_result = val;
			val?.IncRefs();
		}
		if (val == null)
		{
			_view.SetResultData(null, null, null, null);
			_view.SetWeldingTorchPosition(null, null);
			_view.SetResultGraphicElementsPaintable(null);
			return;
		}
		IAlgoIO algoIO = val.GetAlgoIO(AlgoTypeIO.ProfileSmoother);
		List<Vertex2F> inputPoints = ((algoIO == null) ? val.SrcPoints : ((ProfileSmootherIO)algoIO).Points);
		Vertex2F? resultPoint = null;
		Vertex2F? recordedPoint = null;
		Segment2F resultSegment = null;
		if (val.DefaultPoint.IsValid)
		{
			resultPoint = val.DefaultPoint;
		}
		else if (DoubleHelper.IsNumber(val.DefaultPoint.X))
		{
			resultSegment = _sensorRangeProvider.GetVertical(val.DefaultPoint.X);
		}
		if (val.RecordedDefaultPoint.IsValid)
		{
			recordedPoint = val.RecordedDefaultPoint;
		}
		_view.SetResultData(inputPoints, resultPoint, resultSegment, recordedPoint);
		IAlgoIO algoIO2 = val.AlgoIOs[val.MainAlgoIndex];
		IResultGraphicElementsPaintable resultGraphicElementsPaintable = _resultFiller.GetResultGraphicElementsPaintable(algoIO2, _debug);
		_view.SetResultGraphicElementsPaintable(resultGraphicElementsPaintable);
	}

	public void Repaint()
	{
		if (IsEnabled)
		{
			_view.Repaint();
		}
	}
}
