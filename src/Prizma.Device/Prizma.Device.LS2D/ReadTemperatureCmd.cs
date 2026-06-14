namespace Prizma.Device.LS2D;

internal sealed class ReadTemperatureCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 160 };

	private static readonly double _binCodeCoeff = Utils.GetBinCodeCoeff(8);

	public static ReadTemperatureCmd Instance { get; } = new ReadTemperatureCmd();


	public override CommandType Type => CommandType.ReadTemperature;

	public override string Identity { get; } = MessagesLS.Msg.Get(2119);


	public override byte[] RequestData => _request;

	private ReadTemperatureCmd()
	{
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (data.Length < 3)
		{
			return CommandResult.ErrorResult;
		}
		int offset = 1;
		return new ReadTemperatureCmdResult(Utils.BinToNumber(data, offset, _binCodeCoeff));
	}
}
