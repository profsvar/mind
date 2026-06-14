namespace Prizma.Device.LS2D;

internal sealed class FakeReadProfileFlowCmd : Command
{
	public static FakeReadProfileFlowCmd Instance { get; } = new FakeReadProfileFlowCmd();


	public override CommandType Type => CommandType.ReadProfileFlow;

	public override string Identity { get; } = MessagesLS.Msg.Get(2109);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	public override bool UseMeasurementHolder => true;

	private FakeReadProfileFlowCmd()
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
