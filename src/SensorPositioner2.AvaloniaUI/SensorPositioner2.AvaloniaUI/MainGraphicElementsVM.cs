using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MainGraphicElementsVM : BaseVM, IGraphicElementsView
{
	private readonly RenderingSource _renderingSource;

	private Rectangle2F _virtualScreen;

	private int _invalidateSource;

	public Rectangle2F VirtualScreen
	{
		get
		{
			return _virtualScreen;
		}
		set
		{
			SetPropertyWithNotify(ref _virtualScreen, value, "VirtualScreen");
		}
	}

	public int InvalidateSource
	{
		get
		{
			return _invalidateSource;
		}
		set
		{
			SetPropertyWithNotify(ref _invalidateSource, value, "InvalidateSource");
		}
	}

	public RenderingSource CurrentRenderingSource => _renderingSource;

	public MainGraphicElementsVM()
	{
		_renderingSource = new RenderingSource();
	}

	public void SetVirtualScreen(Rectangle2F val)
	{
		VirtualScreen = val;
		InvalidateSource++;
	}

	public void SetSensorRange(Segment2F[] val)
	{
		_renderingSource.SensorRange = val;
	}

	public void SetMinWidthLimit(Segment2F val)
	{
		_renderingSource.MinWidthLimit = val;
	}

	public void SetMaxWidthLimit(Segment2F val)
	{
		_renderingSource.MaxWidthLimit = val;
	}

	public void SetTarget(Vertex2F? center, Segment2F[] zone)
	{
		_renderingSource.TargetCenter = center;
		_renderingSource.TargetZone = zone;
	}

	public void SetWeldingTorchPosition(Segment2F segmentX, Segment2F segmentY)
	{
		_renderingSource.WeldingTorchPositionX = segmentX;
		_renderingSource.WeldingTorchPositionY = segmentY;
	}

	public void SetResultData(IList<Vertex2F> inputPoints, Vertex2F? resultPoint, Segment2F resultSegment, Vertex2F? recordedPoint)
	{
		_renderingSource.InputPoints = inputPoints;
		_renderingSource.ResultPoint = resultPoint;
		_renderingSource.ResultSegment = resultSegment;
		_renderingSource.RecordedPoint = recordedPoint;
	}

	public void SetResultGraphicElementsPaintable(IResultGraphicElementsPaintable paintable)
	{
		_renderingSource.ResultPaintable = paintable;
	}

	public void Repaint()
	{
		InvalidateSource++;
	}
}
