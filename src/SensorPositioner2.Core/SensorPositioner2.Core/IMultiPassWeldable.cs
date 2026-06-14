using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IMultiPassWeldable
{
	bool Success { get; }

	double TotalWidth { get; }

	double WeldableWidth { get; }

	Vertex2F LeftWeldablePosition { get; }

	Vertex2F RightWeldablePosition { get; }

	void ApplyMultiPass(IMultiPassWeldingIO val);
}
