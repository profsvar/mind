using System;

namespace Prizma.Device.LS2D;

internal sealed class WriteSpecialBlockCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.WriteSpecialBlock;

	public override string Identity { get; } = MessagesLS.Msg.Get(2127);


	public override byte[] RequestData => _request;

	public WriteSpecialBlockCmd(byte[] data, int offset, int count, int blockOffset)
	{
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		int num = data.Length;
		checked
		{
			if (offset < 0 || count <= 0 || offset + count > num || blockOffset < 0 || blockOffset + count > 255)
			{
				throw new ArgumentOutOfRangeException();
			}
			_request = new byte[count + 3];
			_request[0] = 139;
			_request[1] = (byte)blockOffset;
			_request[2] = (byte)count;
			Buffer.BlockCopy(data, offset, _request, 3, count);
		}
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.ReadSpecialBlock)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}
}
