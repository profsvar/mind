using System;
using System.Diagnostics;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class ReadProfileFlowCmd : Command
{
	private readonly Action<LS2DProfile> _action;

	private readonly ITraceable _traceable;

	private readonly double _binCodeCoeff;

	private readonly object _locker = new object();

	private RectangleInt _videoFrameRegion;

	private bool _enabled;

	private bool _enableSignalStrength;

	public override CommandType Type => CommandType.ReadProfileFlow;

	public override string Identity { get; } = MessagesLS.Msg.Get(2109);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Flow;

	public override bool UseMeasurementHolder => true;

	public ReadProfileFlowCmd(double binCodeCoeff, RectangleInt region, Action<LS2DProfile> action, ITraceable traceable = null)
	{
		_action = action ?? throw new ArgumentNullException();
		_traceable = traceable;
		_binCodeCoeff = binCodeCoeff;
		_videoFrameRegion = region;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseMeasurementHolder;
	}

	public void SetVideoFrameRegion(RectangleInt region)
	{
		lock (_locker)
		{
			_videoFrameRegion = region;
		}
	}

	public void SetEnabled(bool value)
	{
		lock (_locker)
		{
			_enabled = value;
		}
	}

	public void SetOptions(bool enableSignalStrength)
	{
		lock (_locker)
		{
			_enableSignalStrength = enableSignalStrength;
		}
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		if (data.Length != 4104)
		{
			return data.Length == 5160;
		}
		return true;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		RectangleInt videoFrameRegion;
		bool enableSignalStrength;
		lock (_locker)
		{
			if (!_enabled)
			{
				return null;
			}
			videoFrameRegion = _videoFrameRegion;
			enableSignalStrength = _enableSignalStrength;
		}
		if (Utils.UnpackProfileData(data, _binCodeCoeff, videoFrameRegion, enableSignalStrength, out var profile))
		{
			_action(profile);
		}
		else
		{
			_traceable?.Trace(TraceEventType.Information, 2209);
		}
		return null;
	}
}
