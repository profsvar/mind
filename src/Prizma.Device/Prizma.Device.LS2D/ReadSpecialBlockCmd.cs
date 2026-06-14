using System;

namespace Prizma.Device.LS2D;

internal sealed class ReadSpecialBlockCmd : Command
{
	private readonly byte[] _request;

	private readonly byte _blockOffset;

	private readonly byte _count;

	public override CommandType Type => CommandType.ReadSpecialBlock;

	public override string Identity { get; } = MessagesLS.Msg.Get(2126);


	public override byte[] RequestData => _request;

	public ReadSpecialBlockCmd(int offset, int count)
	{
		checked
		{
			if (offset < 0 || count <= 0 || offset + count > 255)
			{
				throw new ArgumentOutOfRangeException();
			}
			_blockOffset = (byte)offset;
			_count = (byte)count;
			_request = new byte[3] { 138, _blockOffset, _count };
		}
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.WriteSpecialBlock)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		int num = 1;
		if (data.Length < checked(_count + num))
		{
			return CommandResult.ErrorResult;
		}
		return new ReadSpecialBlockCmdResult(data, num, _count, _blockOffset);
	}
}
