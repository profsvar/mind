using System;
using System.Runtime.InteropServices;

namespace Prizma.Base;

[StructLayout(LayoutKind.Explicit, Pack = 1)]
internal struct FourByteConverter
{
	[FieldOffset(0)]
	private readonly int _value;

	[FieldOffset(0)]
	private readonly uint _uValue;

	[FieldOffset(0)]
	private readonly float _fValue;

	[FieldOffset(0)]
	private byte _byte1;

	[FieldOffset(1)]
	private byte _byte2;

	[FieldOffset(2)]
	private byte _byte3;

	[FieldOffset(3)]
	private byte _byte4;

	public int IntValue => _value;

	public uint UIntValue => _uValue;

	public float FloatValue => _fValue;

	public byte Byte1 => _byte1;

	public byte Byte2 => _byte2;

	public byte Byte3 => _byte3;

	public byte Byte4 => _byte4;

	public FourByteConverter(int value)
	{
		this = default(FourByteConverter);
		_value = value;
	}

	public FourByteConverter(uint value)
	{
		this = default(FourByteConverter);
		_uValue = value;
	}

	public FourByteConverter(float value)
	{
		this = default(FourByteConverter);
		_fValue = value;
	}

	public FourByteConverter(byte[] buffer, int offset)
	{
		this = default(FourByteConverter);
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset < 0 || offset + 4 > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			_byte1 = buffer[offset++];
			_byte2 = buffer[offset++];
			_byte3 = buffer[offset++];
			_byte4 = buffer[offset];
		}
	}

	public FourByteConverter Reverse()
	{
		FourByteConverter result = default(FourByteConverter);
		result._byte1 = _byte4;
		result._byte2 = _byte3;
		result._byte3 = _byte2;
		result._byte4 = _byte1;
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
			if (offset < 0 || offset + 4 > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			buffer[offset++] = _byte1;
			buffer[offset++] = _byte2;
			buffer[offset++] = _byte3;
			buffer[offset] = _byte4;
		}
	}
}
