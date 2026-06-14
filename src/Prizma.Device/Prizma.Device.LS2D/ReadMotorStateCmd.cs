namespace Prizma.Device.LS2D;

internal sealed class ReadMotorStateCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 160 };

	public static ReadMotorStateCmd Instance { get; } = new ReadMotorStateCmd();


	public override CommandType Type => CommandType.ReadMotorState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2161);


	public override byte[] RequestData => _request;

	private ReadMotorStateCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.ReadMotorStateFlow)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		return data.Length == 50;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		return new ReadMotorStateCmdResult(Utils.ParseMotorPCBState(data, 0));
	}
}
