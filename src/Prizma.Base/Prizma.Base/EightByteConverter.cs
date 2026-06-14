using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit, Pack = 1)]
internal struct EightByteConverter
{
	[FieldOffset(0)]
	private readonly long _value;

	[FieldOffset(0)]
	private readonly ulong _uValue;

	[FieldOffset(0)]
	private readonly double _dValue;

	[FieldOffset(0)]
	private byte _byte1;

	[FieldOffset(1)]
	private byte _byte2;

	[FieldOffset(2)]
	private byte _byte3;

	[FieldOffset(3)]
	private byte _byte4;

	[FieldOffset(4)]
	private byte _byte5;

	[FieldOffset(5)]
	private byte _byte6;

	[FieldOffset(6)]
	private byte _byte7;

	[FieldOffset(7)]
	private byte _byte8;

	public long LongValue => _value;

	public ulong ULongValue => _uValue;

	public double DoubleValue => _dValue;

	public byte Byte1 => _byte1;

	public byte Byte2 => _byte2;

	public byte Byte3 => _byte3;

	public byte Byte4 => _byte4;

	public byte Byte5 => _byte5;

	public byte Byte6 => _byte6;

	public byte Byte7 => _byte7;

	public byte Byte8 => _byte8;

	public EightByteConverter(long value)
	{
		this = default(EightByteConverter);
		_value = value;
	}

	public EightByteConverter(ulong value)
	{
		this = default(EightByteConverter);
		_uValue = value;
	}

	public EightByteConverter(double value)
	{
		this = default(EightByteConverter);
		_dValue = value;
	}

	public EightByteConverter(byte[] buffer, int offset)
	{
		this = default(EightByteConverter);
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset < 0 || offset + 8 > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			_byte1 = buffer[offset++];
			_byte2 = buffer[offset++];
			_byte3 = buffer[offset++];
			_byte4 = buffer[offset++];
			_byte5 = buffer[offset++];
			_byte6 = buffer[offset++];
			_byte7 = buffer[offset++];
			_byte8 = buffer[offset];
		}
	}

	public EightByteConverter Reverse()
	{
		EightByteConverter result = default(EightByteConverter);
		result._byte1 = _byte8;
		result._byte2 = _byte7;
		result._byte3 = _byte6;
		result._byte4 = _byte5;
		result._byte5 = _byte4;
		result._byte6 = _byte3;
		result._byte7 = _byte2;
		result._byte8 = _byte1;
		return result;
	}

	public void WriteTo(byte[] buffer, int offset)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		if (offset < 0 || checked(offset + 8) > buffer.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		UnsafeWriteTo(buffer, offset);
	}

	internal void UnsafeWriteTo(byte[] buffer, int offset)
	{
		checked
		{
			buffer[offset++] = _byte1;
			buffer[offset++] = _byte2;
			buffer[offset++] = _byte3;
			buffer[offset++] = _byte4;
			buffer[offset++] = _byte5;
			buffer[offset++] = _byte6;
			buffer[offset++] = _byte7;
			buffer[offset] = _byte8;
		}
	}
}
