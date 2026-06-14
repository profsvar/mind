using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit, Pack = 1)]
internal struct TwoByteConverter
{
	[FieldOffset(0)]
	private readonly short _value;

	[FieldOffset(0)]
	private readonly ushort _uValue;

	[FieldOffset(0)]
	private byte _byte1;

	[FieldOffset(1)]
	private byte _byte2;

	public short ShortValue => _value;

	public ushort UShortValue => _uValue;

	public byte Byte1 => _byte1;

	public byte Byte2 => _byte2;

	public TwoByteConverter(short value)
	{
		this = default(TwoByteConverter);
		_value = value;
	}

	public TwoByteConverter(ushort value)
	{
		this = default(TwoByteConverter);
		_uValue = value;
	}

	public TwoByteConverter(byte[] buffer, int offset)
	{
		this = default(TwoByteConverter);
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset < 0 || offset + 2 > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			_byte1 = buffer[offset++];
			_byte2 = buffer[offset];
		}
	}

	public TwoByteConverter Reverse()
	{
		TwoByteConverter result = default(TwoByteConverter);
		result._byte1 = _byte2;
		result._byte2 = _byte1;
		return result;
	}

	public void WriteTo(byte[] buffer, int offset)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset < 0 || offset + 2 > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			buffer[offset++] = _byte1;
			buffer[offset] = _byte2;
		}
	}
}
