namespace Prizma.Device.LS2D;

internal sealed class ResetTimestampCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 249 };

	public static ResetTimestampCmd Instance { get; } = new ResetTimestampCmd();


	public override CommandType Type => CommandType.ResetTimestamp;

	public override string Identity { get; } = MessagesLS.Msg.Get(2122);


	public override byte[] RequestData => _request;

	public override bool UseTimestamp => true;

	private ResetTimestampCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseTimestamp;
	}
}
