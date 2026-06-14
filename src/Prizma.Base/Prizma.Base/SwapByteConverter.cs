using System;

namespace Prizma.Base;

internal sealed class SwapByteConverter : IEndianConverter
{
	public bool IsLittleEndian => !BitConverter.IsLittleEndian;

	public short GetShort(byte[] buffer, int offset)
	{
		return new TwoByteConverter(buffer, offset).Reverse().ShortValue;
	}

	public ushort GetUShort(byte[] buffer, int offset)
	{
		return new TwoByteConverter(buffer, offset).Reverse().UShortValue;
	}

	public int GetInt(byte[] buffer, int offset)
	{
		return new FourByteConverter(buffer, offset).Reverse().IntValue;
	}

	public uint GetUInt(byte[] buffer, int offset)
	{
		return new FourByteConverter(buffer, offset).Reverse().UIntValue;
	}

	public float GetFloat(byte[] buffer, int offset)
	{
		return new FourByteConverter(buffer, offset).Reverse().FloatValue;
	}

	public long GetLong(byte[] buffer, int offset)
	{
		return new EightByteConverter(buffer, offset).Reverse().LongValue;
	}

	public ulong GetULong(byte[] buffer, int offset)
	{
		return new EightByteConverter(buffer, offset).Reverse().ULongValue;
	}

	public double GetDouble(byte[] buffer, int offset)
	{
		return new EightByteConverter(buffer, offset).Reverse().DoubleValue;
	}

	public Vertex2F GetVertex2F(byte[] buffer, int offset)
	{
		double doubleValue = new EightByteConverter(buffer, offset).Reverse().DoubleValue;
		double doubleValue2 = new EightByteConverter(buffer, checked(offset + 8)).Reverse().DoubleValue;
		return new Vertex2F(doubleValue, doubleValue2);
	}

	public void Convert(short v, byte[] buffer, int offset)
	{
		new TwoByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(ushort v, byte[] buffer, int offset)
	{
		new TwoByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(int v, byte[] buffer, int offset)
	{
		new FourByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(uint v, byte[] buffer, int offset)
	{
		new FourByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(float v, byte[] buffer, int offset)
	{
		new FourByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(long v, byte[] buffer, int offset)
	{
		new EightByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(ulong v, byte[] buffer, int offset)
	{
		new EightByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(double v, byte[] buffer, int offset)
	{
		new EightByteConverter(v).Reverse().WriteTo(buffer, offset);
	}

	public void Convert(Vertex2F v, byte[] buffer, int offset)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset < 0 || offset + 16 > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			new EightByteConverter(v.X).Reverse().UnsafeWriteTo(buffer, offset);
			new EightByteConverter(v.Y).Reverse().UnsafeWriteTo(buffer, offset + 8);
		}
	}
}
