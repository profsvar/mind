using System;

namespace Prizma.Device.LS2D;

internal sealed class SetMotorPositionCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetMotorPosition;

	public override string Identity { get; } = MessagesLS.Msg.Get(2162);


	public override byte[] RequestData => _request;

	public MotorSwitch Motor { get; }

	public SetMotorPositionCmd(MotorSwitch motor, int? position, int? encPosition)
	{
		byte b;
		byte b2;
		switch (motor)
		{
		case MotorSwitch.Motor1:
			b = 4;
			b2 = 32;
			break;
		case MotorSwitch.Motor2:
			b = 8;
			b2 = 64;
			break;
		case MotorSwitch.Motor3:
			b = 16;
			b2 = 128;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		int num;
		if (position.HasValue)
		{
			num = (encPosition.HasValue ? 11 : 6);
		}
		else
		{
			if (!encPosition.HasValue)
			{
				throw new ArgumentException();
			}
			num = 6;
		}
		_request = new byte[num];
		_request[0] = 161;
		int num2 = 1;
		checked
		{
			if (position.HasValue)
			{
				_request[num2] = b;
				Device.EndianConv.Convert(position.Value, _request, num2 + 1);
				num2 += 5;
			}
			if (encPosition.HasValue)
			{
				_request[num2] = b2;
				Device.EndianConv.Convert(encPosition.Value, _request, num2 + 1);
				num2 += 5;
			}
			Motor = motor;
		}
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.RunningMotor && ((RunningMotorCmd)anotherCommand).Motor == Motor)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}
}
