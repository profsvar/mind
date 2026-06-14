using System;

namespace Prizma.Device.LS2D;

internal sealed class WriteToFlashCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.WriteToFlash;

	public override string Identity { get; } = MessagesLS.Msg.Get(2103);


	public override byte[] RequestData => _request;

	public WriteToFlashCmd(byte[] data, int offset, int count)
	{
		_request = new byte[257];
		_request[0] = 132;
		count = Math.Min(count, checked(_request.Length - 1));
		Buffer.BlockCopy(data, offset, _request, 1, count);
	}
}
