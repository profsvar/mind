namespace Prizma.Device.LS2D;

public class ReadVideoFrameCmdResult : CommandResult
{
	public LS2DVideoFrame VideoFrame { get; }

	internal ReadVideoFrameCmdResult(LS2DVideoFrame videoFrame)
		: base(succeeded: true)
	{
		VideoFrame = videoFrame;
	}
}
