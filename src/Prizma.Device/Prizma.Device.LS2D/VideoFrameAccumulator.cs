using System;
using System.Collections;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class VideoFrameAccumulator
{
	private readonly byte[] _videoData;

	private readonly BitArray _rowBitMask;

	public RectangleInt Region { get; }

	public int Width => Region.Width;

	public int Height => Region.Height;

	public int FrameIndex { get; }

	public int RowsFilled { get; private set; }

	public int LastRow { get; private set; }

	public bool IsHalfFilled => RowsFilled >= Height >> 1;

	public bool IsReady => RowsFilled == Height;

	public VideoFrameAccumulator(RectangleInt region, int frameIndex)
	{
		if (region.IsZeroArea)
		{
			throw new ArgumentOutOfRangeException();
		}
		Region = region;
		FrameIndex = frameIndex;
		LastRow = -1;
		_videoData = new byte[region.Area];
		_rowBitMask = new BitArray(region.Height);
	}

	public bool TryAddRow(int rowIndex, byte[] rowData, int offset, int count)
	{
		if (rowIndex >= Height || _rowBitMask[rowIndex] || count < Width)
		{
			return false;
		}
		checked
		{
			Buffer.BlockCopy(rowData, offset, _videoData, Width * rowIndex, Width);
			_rowBitMask[rowIndex] = true;
			RowsFilled++;
			LastRow = rowIndex;
			return true;
		}
	}

	public LS2DVideoFrame GetVideoFrame()
	{
		if (!IsReady)
		{
			throw new InvalidOperationException();
		}
		return new LS2DVideoFrame(_videoData, Region, FrameIndex);
	}
}
