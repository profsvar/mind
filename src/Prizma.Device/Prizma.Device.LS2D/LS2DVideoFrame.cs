using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class LS2DVideoFrame : VideoSubFrame
{
	public int Index { get; }

	public LS2DVideoFrame(byte[] videoData, RectangleInt region, int index = -1)
		: base(videoData, region, 1280, 1024)
	{
		Index = index;
	}

	public LS2DVideoFrame(VideoFrame videoFrame, int originX, int originY, int index = -1)
		: base(videoFrame, originX, originY, 1280, 1024)
	{
		Index = index;
	}

	public LS2DVideoFrame(LS2DVideoFrame otherInstance)
		: base(otherInstance)
	{
		Index = otherInstance.Index;
	}
}
