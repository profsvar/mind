namespace Prizma.Device.LS2D;

internal sealed class SyncTimestampCmd : Command
{
	public static SyncTimestampCmd Instance { get; } = new SyncTimestampCmd();


	public override CommandType Type => CommandType.SyncTimestamp;

	public override string Identity { get; } = MessagesLS.Msg.Get(2125);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	public override bool UseTimestamp => true;

	private SyncTimestampCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseTimestamp;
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
