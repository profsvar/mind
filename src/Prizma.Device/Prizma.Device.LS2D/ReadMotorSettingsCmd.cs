namespace Prizma.Device.LS2D;

internal sealed class ReadMotorSettingsCmd : Command
{
	private static readonly byte[] _request = new byte[3] { 138, 0, 24 };

	public static ReadMotorSettingsCmd Instance { get; } = new ReadMotorSettingsCmd();


	public override CommandType Type => CommandType.ReadMotorSettings;

	public override string Identity { get; } = MessagesLS.Msg.Get(2168);


	public override byte[] RequestData => _request;

	private ReadMotorSettingsCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.SetMotorAccelSpeed)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (data.Length < 25)
		{
			return CommandResult.ErrorResult;
		}
		int num = 1;
		uint uInt = Device.EndianConv.GetUInt(data, num);
		checked
		{
			uint uInt2 = Device.EndianConv.GetUInt(data, num + 4);
			MotorSettings motor1Settings = new MotorSettings(uInt, uInt2);
			uInt = Device.EndianConv.GetUInt(data, num + 8);
			uInt2 = Device.EndianConv.GetUInt(data, num + 12);
			MotorSettings motor2Settings = new MotorSettings(uInt, uInt2);
			uInt = Device.EndianConv.GetUInt(data, num + 16);
			uInt2 = Device.EndianConv.GetUInt(data, num + 20);
			MotorSettings motor3Settings = new MotorSettings(uInt, uInt2);
			return new ReadMotorSettingsCmdResult(motor1Settings, motor2Settings, motor3Settings);
		}
	}
}
