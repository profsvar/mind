using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class VideoFrameMaskGenerator
{
	private int _currentSize = -1;

	private byte[] _buffer;

	private byte[] _clearBuffer;

	public VideoFrame MaskFrame { get; private set; }

	public void Generate(List<Vertex> targets, int width, int height)
	{
		checked
		{
			checkCapacity(width * height);
			Buffer.BlockCopy(_clearBuffer, 0, _buffer, 0, _currentSize);
			foreach (Vertex target in targets)
			{
				if (target.X >= 0 && target.X < width && target.Y >= 0 && target.Y < height)
				{
					int num = target.Y * width + target.X;
					_buffer[num] = byte.MaxValue;
				}
			}
			MaskFrame = new VideoFrame(_buffer, width, height);
		}
	}

	private void checkCapacity(int size)
	{
		if (_currentSize != size)
		{
			_buffer = new byte[size];
			_clearBuffer = new byte[size];
			_currentSize = size;
		}
	}
}
