using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class ReadRetainedProfileCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 34 };

	private readonly double _binCodeCoeff;

	public override CommandType Type => CommandType.ReadRetainedProfile;

	public override string Identity { get; } = MessagesLS.Msg.Get(2106);


	public override byte[] RequestData => _request;

	public override bool UseMeasurementHolder => true;

	public RectangleInt VideoFrameRegion { get; }

	public ReadRetainedProfileCmd(double binCodeCoeff, RectangleInt videoFrameRegion)
	{
		_binCodeCoeff = binCodeCoeff;
		VideoFrameRegion = videoFrameRegion;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		return !anotherCommand.UseMeasurementHolder;
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		return data.Length == 4104;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (Utils.UnpackProfileData(data, _binCodeCoeff, VideoFrameRegion, enableSignalStrength: false, out var profile))
		{
			return new ReadProfileCmdResult(profile);
		}
		return CommandResult.ErrorResult;
	}
}
