using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IExternalSystemState : IRecordable, IRecordable<int>
{
	ExternalSystemType Type { get; }

	Vertex2F WeldingTorchPosition { get; }

	double PositionAlongTheWeld { get; }

	IExternalSystemState Clone();
}
