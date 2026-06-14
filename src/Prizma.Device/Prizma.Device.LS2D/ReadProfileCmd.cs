namespace Prizma.Device.LS2D;

internal sealed class ReadProfileCmd : Command
{
	public static ReadProfileCmd Instance { get; } = new ReadProfileCmd();


	public override CommandType Type => CommandType.ReadProfile;

	public override string Identity { get; } = MessagesLS.Msg.Get(2107);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	public override bool UseMeasurementHolder => true;

	private ReadProfileCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseMeasurementHolder;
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
