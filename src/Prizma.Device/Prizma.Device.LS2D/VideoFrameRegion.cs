using System;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class VideoFrameRegion
{
	private static byte DefaultWMax;

	private static ushort DefaultHMax;

	public ushort HMin { get; }

	public ushort HMax { get; }

	public byte WMin { get; }

	public byte WMax { get; }

	public RectangleInt Region => checked(new RectangleInt(WMin << 3, HMin, WMax - WMin + 1 << 3, HMax - HMin + 1));

	static VideoFrameRegion()
	{
		DefaultWMax = checked((byte)(ConvertWidth(1280) - 1));
		DefaultHMax = 1023;
	}

	public VideoFrameRegion(byte wMin, byte wMax, ushort hMin, ushort hMax)
	{
		if (wMin >= 0 && (wMin & 1) == 0 && wMax <= DefaultWMax && checked(wMax - wMin) >= 1 && hMin >= 0 && hMax <= DefaultHMax && hMin <= hMax)
		{
			WMin = wMin;
			WMax = wMax;
			HMin = hMin;
			HMax = hMax;
		}
		else
		{
			WMin = 0;
			WMax = DefaultWMax;
			HMin = 0;
			HMax = DefaultHMax;
		}
	}

	public VideoFrameRegion(RectangleInt region)
	{
		int num = ConvertWidth(region.X);
		checked
		{
			int num2 = ConvertWidth(region.X2) - 1;
			int y = region.Y;
			int num3 = region.Y2 - 1;
			if (num < 0 || (unchecked((uint)num) & (true ? 1u : 0u)) != 0 || num2 > DefaultWMax || num2 - num < 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (y < 0 || num3 > DefaultHMax || y > num3)
			{
				throw new ArgumentOutOfRangeException();
			}
			WMin = (byte)num;
			WMax = (byte)num2;
			HMin = (ushort)y;
			HMax = (ushort)num3;
		}
	}

	private static int ConvertWidth(int v)
	{
		if (((uint)v & 7u) != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return v >> 3;
	}
}
