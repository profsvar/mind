using System.Diagnostics;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class ReadVideoFrameCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 41 };

	private readonly RectangleInt _region;

	private readonly ITraceable _traceable;

	private readonly object _locker = new object();

	private VideoFrameAccumulator _accumulator;

	public override CommandType Type => CommandType.ReadVideoFrame;

	public override string Identity { get; } = MessagesLS.Msg.Get(2110);


	public override byte[] RequestData => _request;

	public override CommandClass Class => CommandClass.ReadVideoFrame;

	public ReadVideoFrameCmd(RectangleInt region, ITraceable traceable = null)
	{
		_region = region;
		_traceable = traceable;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return Type != anotherCommand.Type;
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		return data.Length >= 4;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		int uShort = Device.EndianConv.GetUShort(data, 0);
		int uShort2 = Device.EndianConv.GetUShort(data, 2);
		lock (_locker)
		{
			if (_accumulator == null)
			{
				_accumulator = new VideoFrameAccumulator(_region, uShort);
			}
			if (_accumulator.FrameIndex == uShort && _accumulator.TryAddRow(uShort2, data, 4, checked(data.Length - 4)))
			{
				if (_accumulator.IsReady)
				{
					return new ReadVideoFrameCmdResult(_accumulator.GetVideoFrame());
				}
				return null;
			}
		}
		_traceable?.Trace(TraceEventType.Information, 2207);
		return null;
	}
}
