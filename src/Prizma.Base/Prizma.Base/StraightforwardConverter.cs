using System;

namespace Prizma.Base;

internal sealed class StraightforwardConverter : IEndianConverter
{
	public bool IsLittleEndian => BitConverter.IsLittleEndian;

	public short GetShort(byte[] buffer, int offset)
	{
		return BitConverter.ToInt16(buffer, offset);
	}

	public ushort GetUShort(byte[] buffer, int offset)
	{
		return BitConverter.ToUInt16(buffer, offset);
	}

	public int GetInt(byte[] buffer, int offset)
	{
		return BitConverter.ToInt32(buffer, offset);
	}

	public uint GetUInt(byte[] buffer, int offset)
	{
		return BitConverter.ToUInt32(buffer, offset);
	}

	public float GetFloat(byte[] buffer, int offset)
	{
		return BitConverter.ToSingle(buffer, offset);
	}

	public long GetLong(byte[] buffer, int offset)
	{
		return BitConverter.ToInt64(buffer, offset);
	}

	public ulong GetULong(byte[] buffer, int offset)
	{
		return BitConverter.ToUInt64(buffer, offset);
	}

	public double GetDouble(byte[] buffer, int offset)
	{
		return BitConverter.ToDouble(buffer, offset);
	}

	public Vertex2F GetVertex2F(byte[] buffer, int offset)
	{
		double x = BitConverter.ToDouble(buffer, offset);
		double y = BitConverter.ToDouble(buffer, checked(offset + 8));
		return new Vertex2F(x, y);
	}

	public void Convert(short v, byte[] buffer, int offset)
	{
		new TwoByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(ushort v, byte[] buffer, int offset)
	{
		new TwoByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(int v, byte[] buffer, int offset)
	{
		new FourByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(uint v, byte[] buffer, int offset)
	{
		new FourByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(float v, byte[] buffer, int offset)
	{
		new FourByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(long v, byte[] buffer, int offset)
	{
		new EightByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(ulong v, byte[] buffer, int offset)
	{
		new EightByteConverter(v).WriteTo(buffer, offset);
	}

	public void Convert(double v, byte[] buffer, int offset)
	{
		new EightByteConverter(v).WriteTo(buffer, offset);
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
			new EightByteConverter(v.X).UnsafeWriteTo(buffer, offset);
			new EightByteConverter(v.Y).UnsafeWriteTo(buffer, offset + 8);
		}
	}
}
