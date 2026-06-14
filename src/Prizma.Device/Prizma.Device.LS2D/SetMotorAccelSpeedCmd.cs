using System;

namespace Prizma.Device.LS2D;

internal sealed class SetMotorAccelSpeedCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetMotorAccelSpeed;

	public override string Identity { get; } = MessagesLS.Msg.Get(2169);


	public override byte[] RequestData => _request;

	public SetMotorAccelSpeedCmd(MotorSwitch motor, uint? speed, uint? acceleration)
	{
		int num;
		int num2;
		if (speed.HasValue)
		{
			num = 0;
			num2 = (acceleration.HasValue ? 8 : 4);
		}
		else
		{
			num = 4;
			if (!acceleration.HasValue)
			{
				throw new ArgumentException();
			}
			num2 = 4;
		}
		checked
		{
			switch (motor)
			{
			case MotorSwitch.Motor2:
				num += 8;
				break;
			case MotorSwitch.Motor3:
				num += 16;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case MotorSwitch.Motor1:
				break;
			}
			_request = new byte[3 + num2];
			_request[0] = 139;
			_request[1] = (byte)num;
			_request[2] = (byte)num2;
			if (speed.HasValue)
			{
				Device.EndianConv.Convert(speed.Value, _request, 3);
			}
			if (acceleration.HasValue)
			{
				Device.EndianConv.Convert(acceleration.Value, _request, num2 - 1);
			}
		}
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.ReadMotorSettings)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}
}
