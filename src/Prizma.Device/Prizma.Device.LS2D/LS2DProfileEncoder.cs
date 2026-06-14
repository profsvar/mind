using System;
using System.Collections.Generic;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class LS2DProfileEncoder
{
	private const int KeyProfileInterval = 200;

	internal static readonly Vertex InvalidValue = new Vertex(65536, 65536);

	private readonly int[] _block;

	private readonly int[] _blockDiff;

	private readonly byte[] _buffer;

	private readonly ulong[] _masks;

	private readonly int[] _counts;

	private readonly int[] _cases;

	private List<Vertex> _keyProfile;

	private int _idx;

	private int _totalCount;

	private bool _needMask;

	private int _sizeCount;

	private int _sizeLimit;

	private int _sizeAccumulator;

	private int _sizeAccumulatorLimit;

	private int _lastKeyProfile;

	public LS2DProfileEncoder()
	{
		_block = new int[64];
		_blockDiff = new int[64];
		_keyProfile = new List<Vertex>();
		_buffer = new byte[8192];
		_masks = new ulong[4];
		_counts = new int[4];
		_cases = new int[14];
	}

	internal static int GetVertexX(Vertex v)
	{
		return v.X;
	}

	internal static int GetVertexY(Vertex v)
	{
		return v.Y;
	}

	public byte[] Encode(LS2DProfile profile, out bool isKeyProfile)
	{
		if (profile.IsCalibrated != true)
		{
			throw new InvalidOperationException();
		}
		isKeyProfile = false;
		List<Vertex> rawSensor = profile.RawSensor;
		EnsureSize64(rawSensor);
		CalcSizeLimits(rawSensor.Count);
		if (_keyProfile.Count != rawSensor.Count || _lastKeyProfile == 200)
		{
			_lastKeyProfile = 0;
			_sizeAccumulator = 0;
			ResetKeyProfile(rawSensor.Count);
			isKeyProfile = true;
		}
		_idx = 0;
		WriteHeader(isKeyProfile, profile.Number, profile.Timestamp);
		int num = rawSensor.Count / 64;
		checked
		{
			for (int i = 0; i < num; i++)
			{
				ResetData();
				FillBlock(rawSensor, i * 64, GetVertexX);
				FindBestLayout();
				WriteBlock();
				ResetData();
				FillBlock(rawSensor, i * 64, GetVertexY);
				FindBestLayout();
				WriteBlock();
			}
			_lastKeyProfile++;
			if (isKeyProfile)
			{
				_keyProfile = rawSensor;
			}
			else if (_idx > _sizeLimit)
			{
				_sizeAccumulator += Math.Max(0, _idx - _sizeLimit);
				if (_sizeAccumulator >= _sizeAccumulatorLimit)
				{
					_lastKeyProfile = 200;
				}
			}
			return ArrayHelper.ArrayCopy(_buffer, 0, _idx);
		}
	}

	private void EnsureSize64(List<Vertex> data)
	{
		int num = data.Count % 64;
		checked
		{
			if (num != 0)
			{
				for (int num2 = 64 - num; num2 > 0; num2--)
				{
					data.Add(InvalidValue);
				}
			}
		}
	}

	private void CalcSizeLimits(int count)
	{
		if (_sizeCount != count)
		{
			_sizeCount = count;
			int num = count / 64;
			int num2 = num / 2;
			checked
			{
				_sizeLimit = num2 * (GetGroupLen(64, 2, includeHeader: false) + GetGroupLen(64, 8, includeHeader: false)) + num * GetGroupLen(64, 4, includeHeader: false);
				_sizeAccumulatorLimit = num * GetGroupLen(64, 16, includeHeader: false) * 4;
			}
		}
	}

	private void ResetKeyProfile(int count)
	{
		if (_keyProfile.Count != count)
		{
			_keyProfile = new List<Vertex>(count);
		}
		else
		{
			_keyProfile.Clear();
		}
		for (int i = 0; i < count; i = checked(i + 1))
		{
			_keyProfile.Add(InvalidValue);
		}
	}

	private void ResetData()
	{
		for (int i = 0; i < 4; i = checked(i + 1))
		{
			_masks[i] = 0uL;
			_counts[i] = 0;
		}
	}

	private void FillBlock(List<Vertex> data, int offset, Func<Vertex, int> extractor)
	{
		_totalCount = 0;
		checked
		{
			for (int i = 0; i < 64; i++, offset++)
			{
				int num = extractor(data[offset]);
				if (num == 65536)
				{
					continue;
				}
				_totalCount++;
				_block[i] = num;
				ulong num2 = unchecked((ulong)(1L << i));
				int num3 = extractor(_keyProfile[offset]);
				if (num3 != 65536)
				{
					int num4 = num - num3;
					int num5 = -1;
					if (((num4 + 2) & -4) == 0)
					{
						num5 = 0;
					}
					else if (((num4 + 8) & -16) == 0)
					{
						num5 = 1;
					}
					else if (((num4 + 128) & -256) == 0)
					{
						num5 = 2;
					}
					if (num5 >= 0)
					{
						_blockDiff[i] = num4;
						_masks[num5] |= num2;
						_counts[num5]++;
						continue;
					}
				}
				_masks[3] |= num2;
				_counts[3]++;
			}
			_needMask = _totalCount < 64;
		}
	}

	private void FindBestLayout()
	{
		int num = _counts[0];
		int num2 = _counts[1];
		int num3 = _counts[2];
		int num4 = _counts[3];
		ulong num5 = _masks[0];
		ulong num6 = _masks[1];
		ulong num7 = _masks[2];
		ulong num8 = _masks[3];
		if (_totalCount == 0)
		{
			return;
		}
		int groupLen = GetGroupLen(num, 2);
		int[] cases = _cases;
		cases[0] = (cases[4] = (cases[5] = (cases[6] = (cases[10] = (cases[11] = (cases[12] = groupLen))))));
		checked
		{
			groupLen = GetGroupLen(num + num2, 4);
			cases[1] = (cases[7] = (cases[8] = (cases[13] = groupLen)));
			groupLen = GetGroupLen(num + num2 + num3, 8);
			cases[2] = (cases[9] = groupLen);
			groupLen = GetGroupLen(num + num2 + num3 + num4, 16);
			cases[3] = groupLen;
			groupLen = GetGroupLen(num2, 4);
			cases[4] += groupLen;
			cases[10] += groupLen;
			cases[11] += groupLen;
			groupLen = GetGroupLen(num3, 8);
			cases[7] += groupLen;
			cases[10] += groupLen;
			cases[13] += groupLen;
			groupLen = GetGroupLen(num2 + num3, 8);
			cases[5] += groupLen;
			cases[12] += groupLen;
			groupLen = GetGroupLen(num4, 16);
			cases[9] += groupLen;
			cases[12] += groupLen;
			cases[13] += groupLen;
			groupLen = GetGroupLen(num3 + num4, 16);
			cases[8] += groupLen;
			cases[11] += groupLen;
			groupLen = GetGroupLen(num2 + num3 + num4, 16);
			cases[6] += groupLen;
			groupLen = int.MaxValue;
			if (num4 > 0)
			{
				cases[0] = (cases[1] = (cases[2] = (cases[4] = (cases[5] = (cases[7] = (cases[10] = groupLen))))));
			}
			else if (num3 > 0)
			{
				cases[0] = (cases[1] = (cases[4] = groupLen));
			}
			else if (num2 > 0)
			{
				cases[0] = groupLen;
			}
			groupLen = cases[0];
			int num9 = 0;
			for (int i = 1; i < cases.Length; i++)
			{
				if (cases[i] < groupLen)
				{
					groupLen = cases[i];
					num9 = i;
				}
			}
			ResetData();
			switch (num9)
			{
			case 0:
				_masks[0] = num5;
				_counts[0] = num;
				break;
			case 1:
				_masks[1] = num5 | num6;
				_counts[1] = num + num2;
				break;
			case 2:
				_masks[2] = num5 | num6 | num7;
				_counts[2] = num + num2 + num3;
				break;
			case 3:
				_masks[3] = num5 | num6 | num7 | num8;
				_counts[3] = num + num2 + num3 + num4;
				break;
			case 4:
				_masks[0] = num5;
				_masks[1] = num6;
				_counts[0] = num;
				_counts[1] = num2;
				break;
			case 5:
				_masks[0] = num5;
				_masks[2] = num6 | num7;
				_counts[0] = num;
				_counts[2] = num2 + num3;
				break;
			case 6:
				_masks[0] = num5;
				_masks[3] = num6 | num7 | num8;
				_counts[0] = num;
				_counts[3] = num2 + num3 + num4;
				break;
			case 7:
				_masks[1] = num5 | num6;
				_masks[2] = num7;
				_counts[1] = num + num2;
				_counts[2] = num3;
				break;
			case 8:
				_masks[1] = num5 | num6;
				_masks[3] = num7 | num8;
				_counts[1] = num + num2;
				_counts[3] = num3 + num4;
				break;
			case 9:
				_masks[2] = num5 | num6 | num7;
				_masks[3] = num8;
				_counts[2] = num + num2 + num3;
				_counts[3] = num4;
				break;
			case 10:
				_masks[0] = num5;
				_masks[1] = num6;
				_masks[2] = num7;
				_counts[0] = num;
				_counts[1] = num2;
				_counts[2] = num3;
				break;
			case 11:
				_masks[0] = num5;
				_masks[1] = num6;
				_masks[3] = num7 | num8;
				_counts[0] = num;
				_counts[1] = num2;
				_counts[3] = num3 + num4;
				break;
			case 12:
				_masks[0] = num5;
				_masks[2] = num6 | num7;
				_masks[3] = num8;
				_counts[0] = num;
				_counts[2] = num2 + num3;
				_counts[3] = num4;
				break;
			case 13:
				_masks[1] = num5 | num6;
				_masks[2] = num7;
				_masks[3] = num8;
				_counts[1] = num + num2;
				_counts[2] = num3;
				_counts[3] = num4;
				break;
			}
		}
	}

	private void WriteHeader(bool isKeyProfile, int number, int timestamp)
	{
		checked
		{
			_buffer[_idx++] = 240;
			_buffer[_idx++] = (byte)(isKeyProfile ? 1 : 0);
			Device.EndianConv.Convert(number, _buffer, _idx);
			_idx += 4;
			Device.EndianConv.Convert(timestamp, _buffer, _idx);
			_idx += 4;
		}
	}

	private void WriteBlock()
	{
		int num = 0;
		int num2 = 0;
		int num3 = -1;
		checked
		{
			for (int i = 0; i < _counts.Length; i++)
			{
				if (_counts[i] != 0)
				{
					num++;
					num2 |= i << num * 2;
					num3 = i;
				}
			}
			num2 |= num;
			_buffer[_idx] = (byte)num2;
			_idx++;
			if (num != 0)
			{
				if (_counts[0] > 0)
				{
					WriteGroup2(num3 != 0 || _needMask);
				}
				if (_counts[1] > 0)
				{
					WriteGroup4(num3 != 1 || _needMask);
				}
				if (_counts[2] > 0)
				{
					WriteGroup8(num3 != 2 || _needMask);
				}
				if (_counts[3] > 0)
				{
					WriteGroup16(num3 != 3 || _needMask);
				}
			}
		}
	}

	private void WriteGroup2(bool writeMask)
	{
		if (_counts[0] == 0)
		{
			return;
		}
		ulong num = _masks[0];
		WriteGroupHeader(_counts[0], writeMask);
		if (writeMask)
		{
			WriteMask(num);
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		checked
		{
			while (num4 < 64)
			{
				if ((num & 1) != 0L)
				{
					num3 |= _blockDiff[num4] + 2 << num2;
					num2 += 2;
					if (num2 == 8)
					{
						_buffer[_idx] = (byte)num3;
						num2 = 0;
						num3 = 0;
						_idx++;
					}
				}
				num4++;
				num >>= 1;
			}
			if (num2 != 0)
			{
				_buffer[_idx] = (byte)num3;
				_idx++;
			}
		}
	}

	private void WriteGroup4(bool writeMask)
	{
		if (_counts[1] == 0)
		{
			return;
		}
		ulong num = _masks[1];
		WriteGroupHeader(_counts[1], writeMask);
		if (writeMask)
		{
			WriteMask(num);
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		checked
		{
			while (num4 < 64)
			{
				if ((num & 1) != 0L)
				{
					num3 |= _blockDiff[num4] + 8 << num2;
					num2 += 4;
					if (num2 == 8)
					{
						_buffer[_idx] = (byte)num3;
						num2 = 0;
						num3 = 0;
						_idx++;
					}
				}
				num4++;
				num >>= 1;
			}
			if (num2 != 0)
			{
				_buffer[_idx] = (byte)num3;
				_idx++;
			}
		}
	}

	private void WriteGroup8(bool writeMask)
	{
		if (_counts[2] == 0)
		{
			return;
		}
		ulong num = _masks[2];
		WriteGroupHeader(_counts[2], writeMask);
		if (writeMask)
		{
			WriteMask(num);
		}
		int num2 = 0;
		checked
		{
			while (num2 < 64)
			{
				if ((num & 1) != 0L)
				{
					_buffer[_idx] = (byte)(_blockDiff[num2] + 128);
					_idx++;
				}
				num2++;
				num >>= 1;
			}
		}
	}

	private void WriteGroup16(bool writeMask)
	{
		if (_counts[3] == 0)
		{
			return;
		}
		ulong num = _masks[3];
		WriteGroupHeader(_counts[3], writeMask);
		if (writeMask)
		{
			WriteMask(num);
		}
		int num2 = 0;
		checked
		{
			while (num2 < 64)
			{
				if ((num & 1) != 0L)
				{
					Device.EndianConv.Convert(unchecked((ushort)_block[num2]), _buffer, _idx);
					_idx += 2;
				}
				num2++;
				num >>= 1;
			}
		}
	}

	private void WriteGroupHeader(int count, bool writeMask)
	{
		checked
		{
			_buffer[_idx] = (byte)(count | ((!writeMask) ? 128 : 0));
			_idx++;
		}
	}

	private void WriteMask(ulong mask)
	{
		Device.EndianConv.Convert(mask, _buffer, _idx);
		checked
		{
			_idx += 8;
		}
	}

	internal static int GetGroupLen(int count, byte bits, bool includeHeader = true)
	{
		int num = checked(count * bits + 7) / 8;
		if (!includeHeader)
		{
			return num;
		}
		return checked(num + 9);
	}
}
