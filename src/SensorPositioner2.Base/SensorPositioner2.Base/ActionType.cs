namespace SensorPositioner2.Base;

public enum ActionType
{
	TcpModbus = 1,
	DiscreteOutput = 2,
	MotorPCB = 4,
	OptionalMask = 1023,
	ProfileRecording = 1073741824,
	WeldingHistory = int.MinValue
}
