using Prizma.Base;

namespace SensorPositioner2.Core;

internal class TcpModbusState : ExternalSystemState
{
	public override ExternalSystemType Type => ExternalSystemType.TcpModbus;

	public TcpModbusState()
	{
	}

	public TcpModbusState(Vertex2F weldingTorchPosition, double positionAlongTheWeld)
		: base(weldingTorchPosition, positionAlongTheWeld)
	{
	}

	public TcpModbusState(TcpModbusState otherInstance)
		: base(otherInstance)
	{
	}

	public override IExternalSystemState Clone()
	{
		return new TcpModbusState(this);
	}
}
