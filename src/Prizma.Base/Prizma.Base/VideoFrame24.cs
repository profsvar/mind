using System;

namespace Prizma.Base;

public class VideoFrame24 : VideoFrameBase
{
	protected readonly byte[] _videoData;

	public virtual VideoFrame24Format Format { get; }

	public virtual byte[] VideoData => _videoData;

	public VideoFrame24(byte[] videoData, int width, int height, VideoFrame24Format format = VideoFrame24Format.BGR)
		: this(videoData, width, height, checked(3 * width), format)
	{
	}

	public VideoFrame24(byte[] videoData, int width, int height, int stride, VideoFrame24Format format = VideoFrame24Format.BGR)
		: base(width, height, stride)
	{
		if (videoData == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (stride < width * 3)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (videoData.Length < stride * height)
			{
				throw new ArgumentException();
			}
			Format = format;
			_videoData = videoData;
		}
	}

	public VideoFrame24(VideoFrame24 otherInstance)
		: base(otherInstance)
	{
		Format = otherInstance.Format;
		_videoData = otherInstance._videoData;
	}

	public static int GetStride4(int width)
	{
		if (width < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return checked(width * 3 + 3) >> 2 << 2;
	}

	public virtual VideoFrame24 FullCopy()
	{
		return new VideoFrame24(ArrayHelper.ArrayCopy(_videoData), Width, Height, Stride, Format);
	}
}
