using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class ReadIdentificationCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 244 };

	public static ReadIdentificationCmd Instance { get; } = new ReadIdentificationCmd();


	public override CommandType Type => CommandType.ReadIdentification;

	public override string Identity { get; } = MessagesLS.Msg.Get(2101);


	public override byte[] RequestData => _request;

	private ReadIdentificationCmd()
	{
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (data.Length < 33)
		{
			return CommandResult.ErrorResult;
		}
		int num = 1;
		checked
		{
			string address = NetHelper.IPv4AddressToString(Device.EndianConv.GetUInt(data, num + 6));
			int type = data[num + 13];
			string zeroTermString = Utils.GetZeroTermString(data, num + 16, 16);
			return new ReadIdentificationCmdResult(new Identification(address, type, zeroTermString), data, num, data.Length - num);
		}
	}
}
