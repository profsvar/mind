using System;

namespace Prizma.Device.LS2D;

public struct MotorPCBState
{
	public int Timestamp { get; }

	public MotorState Motor1State { get; }

	public MotorState Motor2State { get; }

	public MotorState Motor3State { get; }

	public bool SwIn { get; }

	internal MotorPCBState(int timestamp, MotorState motor1State, MotorState motor2State, MotorState motor3State, bool swIn)
	{
		Timestamp = timestamp;
		Motor1State = motor1State;
		Motor2State = motor2State;
		Motor3State = motor3State;
		SwIn = swIn;
	}

	public MotorState GetMotorState(MotorSwitch sw)
	{
		return sw switch
		{
			MotorSwitch.Motor1 => Motor1State, 
			MotorSwitch.Motor2 => Motor2State, 
			MotorSwitch.Motor3 => Motor3State, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
