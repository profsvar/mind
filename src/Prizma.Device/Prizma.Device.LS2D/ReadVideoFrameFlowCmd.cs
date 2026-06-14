using System;
using System.Diagnostics;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class ReadVideoFrameFlowCmd : Command
{
	private readonly Action<LS2DVideoFrame> _action;

	private readonly ITraceable _traceable;

	private readonly object _locker = new object();

	private readonly Stopwatch _sw;

	private VideoFrameAccumulator _accumulator1;

	private VideoFrameAccumulator _accumulator2;

	private RectangleInt _region;

	private bool _enabled;

	public override CommandType Type => CommandType.ReadVideoFrameFlow;

	public override string Identity { get; } = MessagesLS.Msg.Get(2112);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Flow;

	public override bool UseMeasurementHolder => true;

	public long TimeSinceLastPart
	{
		get
		{
			lock (_locker)
			{
				return _sw.ElapsedMilliseconds;
			}
		}
	}

	public ReadVideoFrameFlowCmd(RectangleInt region, Action<LS2DVideoFrame> action, ITraceable traceable = null)
	{
		_action = action ?? throw new ArgumentNullException();
		_region = region;
		_traceable = traceable;
		_sw = new Stopwatch();
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseMeasurementHolder;
	}

	public void SetVideoFrameRegion(RectangleInt region)
	{
		lock (_locker)
		{
			_region = region;
		}
	}

	public void SetEnabled(bool value)
	{
		lock (_locker)
		{
			_enabled = value;
			if (!value)
			{
				_accumulator1 = (_accumulator2 = null);
			}
		}
	}

	public void RestartTimer()
	{
		lock (_locker)
		{
			_sw.Restart();
		}
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		return data.Length >= 4;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		int uShort = Device.EndianConv.GetUShort(data, 0);
		int uShort2 = Device.EndianConv.GetUShort(data, 2);
		LS2DVideoFrame lS2DVideoFrame = null;
		lock (_locker)
		{
			if (!_enabled)
			{
				_sw.Restart();
				return null;
			}
			VideoFrameAccumulator accumulator = _accumulator1;
			VideoFrameAccumulator videoFrameAccumulator;
			if (accumulator != null && accumulator.FrameIndex == uShort)
			{
				videoFrameAccumulator = _accumulator1;
			}
			else
			{
				VideoFrameAccumulator accumulator2 = _accumulator2;
				if (accumulator2 == null || accumulator2.FrameIndex != uShort)
				{
					if (_accumulator2 != null && !_accumulator2.IsReady)
					{
						_traceable?.Trace(TraceEventType.Information, 2208, _accumulator2.FrameIndex, _accumulator2.RowsFilled);
					}
					_accumulator2 = new VideoFrameAccumulator(_region, uShort);
				}
				videoFrameAccumulator = _accumulator2;
				_accumulator2 = _accumulator1;
				_accumulator1 = videoFrameAccumulator;
			}
			if (_accumulator1.IsHalfFilled && _accumulator2 != null && _accumulator2.IsHalfFilled)
			{
				if (!_accumulator2.IsReady)
				{
					_traceable?.Trace(TraceEventType.Information, 2208, _accumulator2.FrameIndex, _accumulator2.RowsFilled);
				}
				_accumulator2 = null;
			}
			if (videoFrameAccumulator.TryAddRow(uShort2, data, 4, checked(data.Length - 4)))
			{
				if (!videoFrameAccumulator.IsReady)
				{
					return null;
				}
				lS2DVideoFrame = videoFrameAccumulator.GetVideoFrame();
			}
		}
		if (lS2DVideoFrame != null)
		{
			_action(lS2DVideoFrame);
		}
		else
		{
			_traceable?.Trace(TraceEventType.Information, 2207);
		}
		return null;
	}
}
