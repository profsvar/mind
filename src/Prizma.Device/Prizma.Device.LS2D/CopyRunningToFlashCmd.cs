namespace Prizma.Device.LS2D;

internal sealed class CopyRunningToFlashCmd : Command
{
	public static CopyRunningToFlashCmd Instance { get; } = new CopyRunningToFlashCmd();


	public override CommandType Type => CommandType.CopyRunningToFlash;

	public override string Identity { get; } = MessagesLS.Msg.Get(2104);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	private CopyRunningToFlashCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return anotherCommand.Type != CommandType.CopyRunningToFlash;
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
