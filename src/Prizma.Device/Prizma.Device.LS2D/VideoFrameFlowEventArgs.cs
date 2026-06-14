namespace Prizma.Device.LS2D;

public struct VideoFrameFlowEventArgs
{
	public LS2DVideoFrame VideoFrame { get; }

	public VideoFrameFlowEventArgs(LS2DVideoFrame videoFrame)
	{
		VideoFrame = videoFrame;
	}
}
