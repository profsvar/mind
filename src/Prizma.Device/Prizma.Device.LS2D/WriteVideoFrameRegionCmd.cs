using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class WriteVideoFrameRegionCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.WriteVideoFrameRegion;

	public override string Identity { get; } = MessagesLS.Msg.Get(2118);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings => true;

	public WriteVideoFrameRegionCmd(RectangleInt region)
	{
		VideoFrameRegion videoFrameRegion = new VideoFrameRegion(region);
		byte[] obj = new byte[9] { 129, 52, 6, 0, 0, 0, 0, 0, 0 };
		obj[3] = videoFrameRegion.WMin;
		obj[4] = videoFrameRegion.WMax;
		_request = obj;
		Device.EndianConv.Convert(videoFrameRegion.HMin, _request, 5);
		Device.EndianConv.Convert(videoFrameRegion.HMax, _request, 7);
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.UseRunningSettings)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}
}
