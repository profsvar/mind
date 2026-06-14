namespace Prizma.Device.LS2D;

internal sealed class AdjustTimestampCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.AdjustTimestamp;

	public override string Identity { get; } = MessagesLS.Msg.Get(2123);


	public override byte[] RequestData => _request;

	public override bool UseTimestamp => true;

	public AdjustTimestampCmd(int correction)
	{
		_request = new byte[5] { 253, 0, 0, 0, 0 };
		Device.EndianConv.Convert(correction, _request, 1);
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseTimestamp;
	}
}
