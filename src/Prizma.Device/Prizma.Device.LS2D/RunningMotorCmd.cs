using System;

namespace Prizma.Device.LS2D;

internal sealed class RunningMotorCmd : Command
{
	private static readonly RunningMotorCmd _instance1 = new RunningMotorCmd(MotorSwitch.Motor1);

	private static readonly RunningMotorCmd _instance2 = new RunningMotorCmd(MotorSwitch.Motor2);

	private static readonly RunningMotorCmd _instance3 = new RunningMotorCmd(MotorSwitch.Motor3);

	public override CommandType Type => CommandType.RunningMotor;

	public override string Identity { get; } = MessagesLS.Msg.Get(2170);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	public MotorSwitch Motor { get; }

	private RunningMotorCmd(MotorSwitch motor)
	{
		Motor = motor;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand == this)
		{
			return false;
		}
		if (anotherCommand.Type != CommandType.SetMotorPosition)
		{
			return true;
		}
		return ((SetMotorPositionCmd)anotherCommand).Motor != Motor;
	}

	public static RunningMotorCmd GetInstance(MotorSwitch motor)
	{
		return motor switch
		{
			MotorSwitch.Motor1 => _instance1, 
			MotorSwitch.Motor2 => _instance2, 
			MotorSwitch.Motor3 => _instance3, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		return false;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		return null;
	}
}
