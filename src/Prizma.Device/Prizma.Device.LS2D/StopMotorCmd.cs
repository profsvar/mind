namespace Prizma.Device.LS2D;

internal sealed class StopMotorCmd : Command
{
	public static StopMotorCmd Instance { get; } = new StopMotorCmd();


	public override CommandType Type => CommandType.StopMotor;

	public override string Identity { get; } = MessagesLS.Msg.Get(2165);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Virtual;

	private StopMotorCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type != CommandType.StopMotor)
		{
			return anotherCommand.Type != CommandType.SetMotorRunControl;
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
