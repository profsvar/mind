using System;

namespace Prizma.Base;

public class VideoFrame32 : VideoFrameBase
{
	protected readonly byte[] _videoData;

	public virtual VideoFrame32Format Format { get; }

	public virtual byte[] VideoData => _videoData;

	public VideoFrame32(byte[] videoData, int width, int height, VideoFrame32Format format = VideoFrame32Format.BGRA)
		: this(videoData, width, height, checked(4 * width), format)
	{
	}

	public VideoFrame32(byte[] videoData, int width, int height, int stride, VideoFrame32Format format = VideoFrame32Format.BGRA)
		: base(width, height, stride)
	{
		if (videoData == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (stride < width * 4)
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

	public VideoFrame32(VideoFrame32 otherInstance)
		: base(otherInstance)
	{
		Format = otherInstance.Format;
		_videoData = otherInstance._videoData;
	}

	public virtual VideoFrame32 FullCopy()
	{
		return new VideoFrame32(ArrayHelper.ArrayCopy(_videoData), Width, Height, Stride, Format);
	}
}
