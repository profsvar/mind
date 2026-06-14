namespace Prizma.Device.LS2D;

internal sealed class LearnTimeVarianceCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.LearnTimeVariance;

	public override string Identity { get; } = MessagesLS.Msg.Get(2124);


	public override byte[] RequestData => _request;

	public override bool UseTimestamp => true;

	public LearnTimeVarianceCmd(uint masterIPAddress)
	{
		_request = new byte[5] { 250, 0, 0, 0, 0 };
		Device.EndianConv.Convert(masterIPAddress, _request, 1);
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseTimestamp;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (data.Length != 32)
		{
			return CommandResult.ErrorResult;
		}
		long num = Device.EndianConv.GetInt(data, 8);
		long num2 = Device.EndianConv.GetInt(data, 14);
		long num3 = Device.EndianConv.GetInt(data, 20);
		return new LearnTimeVarianceCmdResult((int)(checked(Device.EndianConv.GetInt(data, 26) - num3 + num - num2) / 2));
	}
}
