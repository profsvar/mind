using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal interface IMultiPassWeldingIO
{
	MultiPassWeldingType Type { get; }

	bool IsInverted { get; }

	double Position { get; }
}
