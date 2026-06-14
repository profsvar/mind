namespace Prizma.Device.LS2D;

internal sealed class ReadCalibrationTableCmd : Command
{
	public static ReadCalibrationTableCmd Instance { get; } = new ReadCalibrationTableCmd();


	public override CommandType Type => CommandType.ReadCalibrationTable;

	public override string Identity { get; } = MessagesLS.Msg.Get(2121);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	private ReadCalibrationTableCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type != CommandType.ReadCalibrationTable)
		{
			return anotherCommand.Type != CommandType.ReadCalibrationTableBlock;
		}
		return false;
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
