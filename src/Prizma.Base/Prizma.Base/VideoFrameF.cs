using System;

namespace Prizma.Base;

public class VideoFrameF : VideoFrameBase
{
	protected readonly float[] _videoData;

	public virtual float[] VideoData => _videoData;

	public VideoFrameF(float[] videoData, int width, int height)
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

	public VideoFrameF(VideoFrameF otherInstance)
		: base(otherInstance)
	{
		_videoData = otherInstance._videoData;
	}

	public virtual VideoSubFrameF GetSubFrame(int x, int y, int subWidth, int subHeight)
	{
		int width = Width;
		int height = Height;
		checked
		{
			if (x < 0 || y < 0 || subWidth <= 0 || subHeight <= 0 || x + subWidth > width || y + subHeight > height)
			{
				throw new ArgumentOutOfRangeException();
			}
			float[] array = new float[subWidth * subHeight];
			float[] videoData = VideoData;
			int num = x + y * width;
			int num2 = 0;
			int num3 = 0;
			while (num3 < subHeight)
			{
				Array.Copy(videoData, num, array, num2, subWidth);
				num3++;
				num += width;
				num2 += subWidth;
			}
			return new VideoSubFrameF(array, subWidth, subHeight, x, y, width, height);
		}
	}

	public virtual VideoFrameF FullCopy()
	{
		return new VideoFrameF(ArrayHelper.ArrayCopy(_videoData), Width, Height);
	}
}
