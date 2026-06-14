using System;

namespace Prizma.Device.LS2D;

internal sealed class ReadCalibrationTableBlockCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.ReadCalibrationTableBlock;

	public override string Identity { get; } = MessagesLS.Msg.Get(2120);


	public override byte[] RequestData => _request;

	public ReadCalibrationTableBlockCmd(int block)
	{
		if (block < 0 || block > 32767)
		{
			throw new ArgumentOutOfRangeException();
		}
		int v = checked(8388608 + (block << 8));
		_request = new byte[4];
		Device.EndianConv.Convert(v, _request, 0);
		_request[0] = 81;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.ReadCalibrationTable)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (data.Length < 257)
		{
			return CommandResult.ErrorResult;
		}
		int offset = 1;
		return new ReadCalibrationTableBlockCmdResult(data, offset, 256);
	}
}
