namespace Prizma.Device.LS2D;

internal sealed class FakeReadVideoFrameCmd : Command
{
	public static FakeReadVideoFrameCmd Instance { get; } = new FakeReadVideoFrameCmd();


	public override CommandType Type => CommandType.ReadVideoFrame;

	public override string Identity { get; } = MessagesLS.Msg.Get(2110);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	public override bool UseMeasurementHolder => true;

	private FakeReadVideoFrameCmd()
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
