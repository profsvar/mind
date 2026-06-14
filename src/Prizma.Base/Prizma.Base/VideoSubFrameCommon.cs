using System;

namespace Prizma.Base;

public sealed class VideoSubFrameCommon : VideoFrameBase
{
	public int OriginX { get; }

	public int OriginY { get; }

	public int OuterWidth { get; }

	public int OuterHeight { get; }

	public RectangleInt Region => new RectangleInt(OriginX, OriginY, Width, Height);

	public VideoSubFrameCommon(int width, int height, int originX, int originY, int outerWidth, int outerHeight)
		: base(width, height)
	{
		if (checked(originX < 0 || originY < 0 || originX + Width > outerWidth || originY + Height > outerHeight))
		{
			throw new ArgumentOutOfRangeException();
		}
		OriginX = originX;
		OriginY = originY;
		OuterWidth = outerWidth;
		OuterHeight = outerHeight;
	}

	public bool SubIndexToIndex(int subIdx, ref int idx)
	{
		int num = Math.DivRem(subIdx, Width, out var result);
		checked
		{
			result += OriginX;
			num += OriginY;
			if (result >= 0 && result < OuterWidth && num >= 0 && num < OuterHeight)
			{
				idx = num * OuterWidth + result;
				return true;
			}
			return false;
		}
	}

	public bool SubPixelToPixel(int subX, int subY, ref int x, ref int y)
	{
		checked
		{
			x = subX + OriginX;
			y = subY + OriginY;
			if (x >= 0 && x < OuterWidth && y >= 0)
			{
				return y < OuterHeight;
			}
			return false;
		}
	}

	public bool IndexToSubIndex(int idx, ref int subIdx)
	{
		int num = Math.DivRem(idx, OuterWidth, out var result);
		checked
		{
			result -= OriginX;
			num -= OriginY;
			if (result >= 0 && result < Width && num >= 0 && num < Height)
			{
				subIdx = num * Width + result;
				return true;
			}
			return false;
		}
	}

	public bool PixelToSubPixel(int x, int y, ref int subX, ref int subY)
	{
		checked
		{
			subX = x - OriginX;
			subY = y - OriginY;
			if (subX >= 0 && subX < Width && subY >= 0)
			{
				return subY < Height;
			}
			return false;
		}
	}
}
