namespace Prizma.Base;

public class VideoSubFrameF : VideoFrameF
{
	protected readonly VideoSubFrameCommon _subFrame;

	public virtual int OriginX => _subFrame.OriginX;

	public virtual int OriginY => _subFrame.OriginY;

	public virtual int OuterWidth => _subFrame.OuterWidth;

	public virtual int OuterHeight => _subFrame.OuterHeight;

	public virtual RectangleInt Region => _subFrame.Region;

	public VideoSubFrameF(float[] videoData, int width, int height)
		: this(videoData, width, height, 0, 0, width, height)
	{
	}

	public VideoSubFrameF(float[] videoData, RectangleInt region, int outerWidth, int outerHeight)
		: this(videoData, region.Width, region.Height, region.X, region.Y, outerWidth, outerHeight)
	{
	}

	public VideoSubFrameF(float[] videoData, int width, int height, int originX, int originY, int outerWidth, int outerHeight)
		: base(videoData, width, height)
	{
		_subFrame = new VideoSubFrameCommon(Width, Height, originX, originY, outerWidth, outerHeight);
	}

	public VideoSubFrameF(VideoFrameF videoFrame, int originX, int originY, int outerWidth, int outerHeight)
		: base(videoFrame)
	{
		_subFrame = new VideoSubFrameCommon(Width, Height, originX, originY, outerWidth, outerHeight);
	}

	public VideoSubFrameF(VideoSubFrameF otherInstance)
		: base(otherInstance)
	{
		_subFrame = otherInstance._subFrame;
	}

	public virtual bool SubIndexToIndex(int subIdx, ref int idx)
	{
		return _subFrame.SubIndexToIndex(subIdx, ref idx);
	}

	public virtual bool SubPixelToPixel(int subX, int subY, ref int x, ref int y)
	{
		return _subFrame.SubPixelToPixel(subX, subY, ref x, ref y);
	}

	public virtual bool IndexToSubIndex(int idx, ref int subIdx)
	{
		return _subFrame.IndexToSubIndex(idx, ref subIdx);
	}

	public virtual bool PixelToSubPixel(int x, int y, ref int subX, ref int subY)
	{
		return _subFrame.PixelToSubPixel(x, y, ref subX, ref subY);
	}
}
