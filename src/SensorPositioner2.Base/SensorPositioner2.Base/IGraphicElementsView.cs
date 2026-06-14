using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IGraphicElementsView
{
	void SetVirtualScreen(Rectangle2F val);

	void SetSensorRange(Segment2F[] val);

	void SetMinWidthLimit(Segment2F val);

	void SetMaxWidthLimit(Segment2F val);

	void SetTarget(Vertex2F? center, Segment2F[] zone);

	void SetWeldingTorchPosition(Segment2F segmentX, Segment2F segmentY);

	void SetResultData(IList<Vertex2F> inputPoints, Vertex2F? resultPoint, Segment2F resultSegment, Vertex2F? recordedPoint);

	void SetResultGraphicElementsPaintable(IResultGraphicElementsPaintable paintable);

	void Repaint();
}
