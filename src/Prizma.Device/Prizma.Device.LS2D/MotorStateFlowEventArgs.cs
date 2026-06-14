namespace Prizma.Device.LS2D;

public struct MotorStateFlowEventArgs
{
	public MotorPCBState State { get; }

	public MotorStateFlowEventArgs(MotorPCBState state)
	{
		State = state;
	}
}
