using System;

namespace Prizma.Base;

public abstract class VideoFrameBase
{
	public virtual int Width { get; }

	public virtual int Height { get; }

	public virtual int Stride { get; }

	public virtual int Size { get; }

	internal VideoFrameBase(int width, int height)
		: this(width, height, width)
	{
	}

	public VideoFrameBase(int width, int height, int stride)
	{
		if (width <= 0 || height <= 0 || stride < width)
		{
			throw new ArgumentOutOfRangeException();
		}
		Width = width;
		Height = height;
		Stride = stride;
		Size = checked(width * height);
	}

	public VideoFrameBase(VideoFrameBase otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Width = otherInstance.Width;
		Height = otherInstance.Height;
		Stride = otherInstance.Stride;
		Size = otherInstance.Size;
	}
}
