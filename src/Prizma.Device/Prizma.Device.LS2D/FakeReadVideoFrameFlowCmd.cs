namespace Prizma.Device.LS2D;

internal sealed class FakeReadVideoFrameFlowCmd : Command
{
	public static FakeReadVideoFrameFlowCmd Instance { get; } = new FakeReadVideoFrameFlowCmd();


	public override CommandType Type => CommandType.ReadVideoFrameFlow;

	public override string Identity { get; } = MessagesLS.Msg.Get(2112);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	public override bool UseMeasurementHolder => true;

	private FakeReadVideoFrameFlowCmd()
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
