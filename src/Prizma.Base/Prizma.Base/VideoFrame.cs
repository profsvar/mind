using System;

namespace Prizma.Base;

public class VideoFrame : VideoFrameBase
{
	protected readonly byte[] _videoData;

	public virtual byte[] VideoData => _videoData;

	public VideoFrame(byte[] videoData, int width, int height)
		: base(width, height)
	{
		if (videoData == null)
		{
			throw new ArgumentNullException();
		}
		if (videoData.Length != Size)
		{
			throw new ArgumentException();
		}
		_videoData = videoData;
	}

	public VideoFrame(VideoFrame otherInstance)
		: base(otherInstance)
	{
		_videoData = otherInstance._videoData;
	}

	public static int GetStride4(int width)
	{
		if (width < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return checked(width + 3) >> 2 << 2;
	}

	public virtual VideoSubFrame GetSubFrame(int x, int y, int subWidth, int subHeight)
	{
		int width = Width;
		int height = Height;
		checked
		{
			if (x < 0 || y < 0 || subWidth <= 0 || subHeight <= 0 || x + subWidth > width || y + subHeight > height)
			{
				throw new ArgumentOutOfRangeException();
			}
			byte[] array = new byte[subWidth * subHeight];
			byte[] videoData = VideoData;
			int num = x + y * width;
			int num2 = 0;
			int num3 = 0;
			while (num3 < subHeight)
			{
				Buffer.BlockCopy(videoData, num, array, num2, subWidth);
				num3++;
				num += width;
				num2 += subWidth;
			}
			return new VideoSubFrame(array, subWidth, subHeight, x, y, width, height);
		}
	}

	public virtual VideoFrame FullCopy()
	{
		return new VideoFrame(ArrayHelper.ArrayCopy(_videoData), Width, Height);
	}
}
