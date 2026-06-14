using System;

namespace Prizma.Device.LS2D;

internal sealed class RunMotorCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.RunMotor;

	public override string Identity { get; } = MessagesLS.Msg.Get(2164);


	public override byte[] RequestData => _request;

	public RunMotorCmd(MotorSwitch motor, int targetPosition)
	{
		byte b = motor switch
		{
			MotorSwitch.Motor1 => 166, 
			MotorSwitch.Motor2 => 167, 
			MotorSwitch.Motor3 => 168, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		_request = new byte[5] { b, 0, 0, 0, 0 };
		Device.EndianConv.Convert(targetPosition, _request, 1);
	}
}
