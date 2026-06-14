using System;

namespace Prizma.Device.LS2D;

public class ReadMotorStateCmdResult : CommandResult
{
	public MotorPCBState State { get; }

	internal ReadMotorStateCmdResult(MotorPCBState state)
		: base(succeeded: true)
	{
		State = state;
	}

	public MotorState GetMotorState(MotorSwitch sw)
	{
		return sw switch
		{
			MotorSwitch.Motor1 => State.Motor1State, 
			MotorSwitch.Motor2 => State.Motor2State, 
			MotorSwitch.Motor3 => State.Motor3State, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
