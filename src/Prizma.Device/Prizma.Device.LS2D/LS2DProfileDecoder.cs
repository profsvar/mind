using System;
using System.Collections.Generic;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class LS2DProfileDecoder
{
	private const int DefaultSize = 1024;

	private readonly double _binCodeCoeff;

	private readonly int[] _blockX;

	private readonly int[] _blockY;

	private List<Vertex> _keyProfile;

	private int _keyIndex;

	private bool _isKeyProfileValid;

	private byte[] _buffer;

	private int _len;

	private int _idx;

	private ulong _mask;

	public LS2DProfileDecoder(byte dot)
	{
		_binCodeCoeff = Utils.GetBinCodeCoeff(dot);
		_blockX = new int[64];
		_blockY = new int[64];
	}

	public bool Decode(byte[] buffer, int length, out LS2DProfile profile, out bool isKeyProfile)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		if (length <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		profile = default(LS2DProfile);
		_buffer = buffer;
		_len = length;
		_idx = 0;
		if (!ReadHeader(out isKeyProfile, out var number, out var timestamp))
		{
			return false;
		}
		List<Vertex2F> points = new List<Vertex2F>(1024);
		List<Vertex> list = new List<Vertex>(1024);
		bool needKeyBlock = false;
		_keyIndex = 0;
		checked
		{
			while (_idx < length)
			{
				_isKeyProfileValid = _keyProfile != null && _keyProfile.Count >= _keyIndex + 64;
				if (!ReadBlock(_blockX, LS2DProfileEncoder.GetVertexX, ref needKeyBlock))
				{
					return false;
				}
				ulong mask = _mask;
				if (!ReadBlock(_blockY, LS2DProfileEncoder.GetVertexY, ref needKeyBlock))
				{
					return false;
				}
				if (_mask != mask)
				{
					return false;
				}
				BuildProfile(points, list);
				_keyIndex += 64;
			}
			if (needKeyBlock && _keyIndex != _keyProfile.Count)
			{
				return false;
			}
			if (isKeyProfile)
			{
				_keyProfile = (needKeyBlock ? null : new List<Vertex>(list));
			}
			profile = new LS2DProfile(points, number, timestamp, true, null, list, default(LS2DProfile.ExtHeader));
			return true;
		}
	}

	private bool ReadHeader(out bool isKeyProfile, out int number, out int timestamp)
	{
		checked
		{
			if (_idx + 10 <= _len && _buffer[_idx++] == 240)
			{
				byte b = _buffer[_idx++];
				if (b == 0)
				{
					isKeyProfile = false;
				}
				else
				{
					if (b != 1)
					{
						goto IL_00a9;
					}
					isKeyProfile = true;
				}
				number = Device.EndianConv.GetInt(_buffer, _idx);
				_idx += 4;
				timestamp = Device.EndianConv.GetInt(_buffer, _idx);
				_idx += 4;
				return true;
			}
			goto IL_00a9;
		}
		IL_00a9:
		isKeyProfile = false;
		number = (timestamp = 0);
		return false;
	}

	private bool ReadBlock(int[] target, Func<Vertex, int> extractor, ref bool needKeyBlock)
	{
		if (!ReadMeta(out var _, out var group, out var group2, out var group3, out var group4))
		{
			return false;
		}
		needKeyBlock |= group || group2 || group3;
		_mask = ulong.MaxValue;
		if (group && (!_isKeyProfileValid || !ReadGroup2(target, extractor)))
		{
			return false;
		}
		if (group2 && (!_isKeyProfileValid || !ReadGroup4(target, extractor)))
		{
			return false;
		}
		if (group3 && (!_isKeyProfileValid || !ReadGroup8(target, extractor)))
		{
			return false;
		}
		if (group4 && !ReadGroup16(target))
		{
			return false;
		}
		return true;
	}

	private void BuildProfile(List<Vertex2F> points, List<Vertex> rawSensor)
	{
		ulong num = _mask;
		int num2 = 0;
		while (num2 < 64)
		{
			if ((num & 1) == 0L)
			{
				Vertex vertex = new Vertex(_blockX[num2], (short)_blockY[num2]);
				rawSensor.Add(vertex);
				points.Add(Utils.RawPointToPoint(vertex, _binCodeCoeff));
			}
			else
			{
				rawSensor.Add(LS2DProfileEncoder.InvalidValue);
			}
			num2 = checked(num2 + 1);
			num >>= 1;
		}
	}

	private bool ReadGroup2(int[] target, Func<Vertex, int> extractor)
	{
		ulong mask = 0uL;
		if (!ReadGroupHeader(out var count, out var hasMask))
		{
			return false;
		}
		if (hasMask && !ReadGroupMask(out mask))
		{
			return false;
		}
		int groupLen = LS2DProfileEncoder.GetGroupLen(count, 2, includeHeader: false);
		checked
		{
			if (_idx + groupLen > _len)
			{
				return false;
			}
			ulong num = (hasMask ? mask : _mask);
			ulong num2 = 1uL;
			int num3 = 0;
			int num4 = 0;
			int num5 = _keyIndex;
			while (num4 < 64)
			{
				if ((num & num2) != 0L)
				{
					if (count-- == 0)
					{
						return false;
					}
					if ((_mask & num2) == 0L)
					{
						return false;
					}
					int num6 = extractor(_keyProfile[num5]);
					if (num6 == 65536)
					{
						return false;
					}
					_mask &= ~num2;
					int num7 = ((_buffer[_idx] >> num3) & 3) - 2;
					target[num4] = num6 + num7;
					num3 += 2;
					if (num3 == 8)
					{
						num3 = 0;
						_idx++;
					}
				}
				num4++;
				num5++;
				num2 <<= 1;
			}
			if (num3 != 0)
			{
				_idx++;
			}
			if (count == 0)
			{
				if (!hasMask)
				{
					return _mask == 0;
				}
				return true;
			}
			return false;
		}
	}

	private bool ReadGroup4(int[] target, Func<Vertex, int> extractor)
	{
		ulong mask = 0uL;
		if (!ReadGroupHeader(out var count, out var hasMask))
		{
			return false;
		}
		if (hasMask && !ReadGroupMask(out mask))
		{
			return false;
		}
		int groupLen = LS2DProfileEncoder.GetGroupLen(count, 4, includeHeader: false);
		checked
		{
			if (_idx + groupLen > _len)
			{
				return false;
			}
			ulong num = (hasMask ? mask : _mask);
			ulong num2 = 1uL;
			int num3 = 0;
			int num4 = 0;
			int num5 = _keyIndex;
			while (num4 < 64)
			{
				if ((num & num2) != 0L)
				{
					if (count-- == 0)
					{
						return false;
					}
					if ((_mask & num2) == 0L)
					{
						return false;
					}
					int num6 = extractor(_keyProfile[num5]);
					if (num6 == 65536)
					{
						return false;
					}
					_mask &= ~num2;
					int num7 = ((_buffer[_idx] >> num3) & 0xF) - 8;
					target[num4] = num6 + num7;
					num3 += 4;
					if (num3 == 8)
					{
						num3 = 0;
						_idx++;
					}
				}
				num4++;
				num5++;
				num2 <<= 1;
			}
			if (num3 != 0)
			{
				_idx++;
			}
			if (count == 0)
			{
				if (!hasMask)
				{
					return _mask == 0;
				}
				return true;
			}
			return false;
		}
	}

	private bool ReadGroup8(int[] target, Func<Vertex, int> extractor)
	{
		ulong mask = 0uL;
		if (!ReadGroupHeader(out var count, out var hasMask))
		{
			return false;
		}
		if (hasMask && !ReadGroupMask(out mask))
		{
			return false;
		}
		int groupLen = LS2DProfileEncoder.GetGroupLen(count, 8, includeHeader: false);
		checked
		{
			if (_idx + groupLen > _len)
			{
				return false;
			}
			ulong num = (hasMask ? mask : _mask);
			ulong num2 = 1uL;
			int num3 = 0;
			int num4 = _keyIndex;
			while (num3 < 64)
			{
				if ((num & num2) != 0L)
				{
					if (count-- == 0)
					{
						return false;
					}
					if ((_mask & num2) == 0L)
					{
						return false;
					}
					int num5 = extractor(_keyProfile[num4]);
					if (num5 == 65536)
					{
						return false;
					}
					_mask &= ~num2;
					target[num3] = num5 + _buffer[_idx] - 128;
					_idx++;
				}
				num3++;
				num4++;
				num2 <<= 1;
			}
			if (count == 0)
			{
				if (!hasMask)
				{
					return _mask == 0;
				}
				return true;
			}
			return false;
		}
	}

	private bool ReadGroup16(int[] target)
	{
		ulong mask = 0uL;
		if (!ReadGroupHeader(out var count, out var hasMask))
		{
			return false;
		}
		if (hasMask && !ReadGroupMask(out mask))
		{
			return false;
		}
		int groupLen = LS2DProfileEncoder.GetGroupLen(count, 16, includeHeader: false);
		checked
		{
			if (_idx + groupLen > _len)
			{
				return false;
			}
			ulong num = (hasMask ? mask : _mask);
			ulong num2 = 1uL;
			int num3 = 0;
			while (num3 < 64)
			{
				if ((num & num2) != 0L)
				{
					if (count-- == 0)
					{
						return false;
					}
					if ((_mask & num2) == 0L)
					{
						return false;
					}
					_mask &= ~num2;
					target[num3] = Device.EndianConv.GetUShort(_buffer, _idx);
					_idx += 2;
				}
				num3++;
				num2 <<= 1;
			}
			if (count == 0)
			{
				if (!hasMask)
				{
					return _mask == 0;
				}
				return true;
			}
			return false;
		}
	}

	private bool ReadGroupMask(out ulong mask)
	{
		mask = 0uL;
		checked
		{
			if (_idx + 8 > _len)
			{
				return false;
			}
			mask = Device.EndianConv.GetULong(_buffer, _idx);
			_idx += 8;
			return true;
		}
	}

	private bool ReadGroupHeader(out int count, out bool hasMask)
	{
		if (_idx >= _len)
		{
			count = 0;
			hasMask = false;
			return false;
		}
		int num = _buffer[_idx];
		checked
		{
			_idx++;
			count = num & 0x7F;
			hasMask = (num & 0x80) == 0;
			return true;
		}
	}

	private bool ReadMeta(out int groups, out bool group2, out bool group4, out bool group8, out bool group16)
	{
		groups = 0;
		group2 = (group4 = (group8 = (group16 = false)));
		if (_idx >= _len)
		{
			return false;
		}
		int num = _buffer[_idx];
		checked
		{
			_idx++;
			groups = num & 3;
			int num2 = 2;
			int num3 = 0;
			while (num3 < groups)
			{
				switch ((num >> num2) & 3)
				{
				case 0:
					if (group2)
					{
						return false;
					}
					group2 = true;
					break;
				case 1:
					if (group4)
					{
						return false;
					}
					group4 = true;
					break;
				case 2:
					if (group8)
					{
						return false;
					}
					group8 = true;
					break;
				case 3:
					if (group16)
					{
						return false;
					}
					group16 = true;
					break;
				}
				num3++;
				num2 += 2;
			}
			return true;
		}
	}
}
