using System;

namespace Prizma.Base;

public static class EndianConverter
{
	public static IEndianConverter BigEndianConverter { get; }

	public static IEndianConverter LittleEndianConverter { get; }

	static EndianConverter()
	{
		if (BitConverter.IsLittleEndian)
		{
			LittleEndianConverter = new StraightforwardConverter();
			BigEndianConverter = new SwapByteConverter();
		}
		else
		{
			LittleEndianConverter = new SwapByteConverter();
			BigEndianConverter = new StraightforwardConverter();
		}
	}
}
