using Prizma.Base;

namespace SensorPositioner2.Core;

internal class MotorPCBState : ExternalSystemState
{
	public override ExternalSystemType Type => ExternalSystemType.MotorPCB;

	public MotorPCBState()
	{
	}

	public MotorPCBState(Vertex2F weldingTorchPosition, double positionAlongTheWeld)
		: base(weldingTorchPosition, positionAlongTheWeld)
	{
	}

	public MotorPCBState(MotorPCBState otherInstance)
		: base(otherInstance)
	{
	}

	public override IExternalSystemState Clone()
	{
		return new MotorPCBState(this);
	}
}
