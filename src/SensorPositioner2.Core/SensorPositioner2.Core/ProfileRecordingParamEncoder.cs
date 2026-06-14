using System;
using System.Collections.Generic;
using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class ProfileRecordingParamEncoder : IDisposable
{
	private sealed class Data : IDisposable
	{
		public readonly byte[] Buffer;

		public readonly RecordReader Reader;

		public readonly RecordWriter Writer;

		public Dictionary<ulong, Record> Map;

		public Data(IEndianConverter conv)
		{
			Buffer = new byte[16384];
			MemoryStream stream = new MemoryStream(Buffer);
			Reader = new RecordReader(stream, conv);
			Writer = new RecordWriter(stream, conv);
		}

		public void Dispose()
		{
			Reader.ReaderStream.Dispose();
		}
	}

	private const int BufferSize = 16384;

	private static readonly HashSet<ulong> BlacklistKeys = new HashSet<ulong> { 144115188075855872uL };

	private readonly Data _dataRoot;

	private readonly Data _dataKey;

	private readonly Data _data;

	private readonly Data _dataTmp;

	private readonly long[] _headerPos;

	private ulong[] _keys;

	private bool _hasRoot;

	public ProfileRecordingParamEncoder(IEndianConverter conv)
	{
		_dataRoot = new Data(conv);
		_dataKey = new Data(conv);
		_data = new Data(conv);
		_dataTmp = new Data(conv);
		_keys = new ulong[256];
		_headerPos = new long[8];
	}

	public byte[] Encode(ParamSource param, bool isKeyParam)
	{
		if (param == null)
		{
			throw new ArgumentNullException();
		}
		Data obj = ((!_hasRoot || isKeyParam) ? _dataKey : _data);
		byte[] buffer = obj.Buffer;
		obj.Writer.WriterStream.Seek(0L, SeekOrigin.Begin);
		obj.Writer.Write(1, param);
		checked
		{
			int count = (int)obj.Writer.Position;
			obj.Reader.ReaderStream.Seek(0L, SeekOrigin.Begin);
			Record rootRecord = obj.Reader.GetRootRecord();
			Dictionary<ulong, Record> dictionary = (obj.Map = RecordableHelper.CreateLeafMap(obj.Reader, rootRecord.Length, BlacklistKeys));
			Data obj2 = (isKeyParam ? _dataRoot : _dataKey);
			Dictionary<ulong, Record> dictionary2 = obj2.Map;
			byte[] buffer2 = obj2.Buffer;
			if (!_hasRoot)
			{
				Buffer.BlockCopy(buffer, 0, _dataRoot.Buffer, 0, count);
				_dataRoot.Map = new Dictionary<ulong, Record>(dictionary);
				_hasRoot = true;
				dictionary2 = new Dictionary<ulong, Record>();
			}
			Dictionary<ulong, Record> dictionary3 = null;
			foreach (KeyValuePair<ulong, Record> item in dictionary)
			{
				if (!dictionary2.TryGetValue(item.Key, out var value) || item.Value.Length != value.Length || !BufferCompare(buffer, item.Value.DataOffset, buffer2, value.DataOffset, value.Length))
				{
					if (dictionary3 == null)
					{
						dictionary3 = new Dictionary<ulong, Record>();
					}
					dictionary3.Add(item.Key, item.Value);
				}
			}
			if (dictionary3 == null)
			{
				return null;
			}
			ConvertParamMapToBinary(dictionary3, buffer, _dataTmp.Writer);
			return ArrayHelper.ArrayCopy(_dataTmp.Buffer, 0, (int)_dataTmp.Writer.Position);
		}
	}

	private static bool BufferCompare(byte[] buffer1, int offset1, byte[] buffer2, int offset2, int count)
	{
		checked
		{
			int num = offset1 + count;
			while (offset1 < num)
			{
				if (buffer1[offset1] != buffer2[offset2])
				{
					return false;
				}
				offset1++;
				offset2++;
			}
			return true;
		}
	}

	private void ConvertParamMapToBinary(Dictionary<ulong, Record> map, byte[] mapBuffer, RecordWriter writer)
	{
		int count = map.Count;
		if (count > 0)
		{
			if (_keys.Length < count)
			{
				_keys = new ulong[count];
			}
			map.Keys.CopyTo(_keys, 0);
			if (count > 1)
			{
				Array.Sort(_keys, 0, count);
			}
		}
		writer.WriterStream.Seek(0L, SeekOrigin.Begin);
		ulong y = 0uL;
		int headerPosCount = 0;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				ulong num = _keys[i];
				Record record = map[num];
				num = ClearLastByte(num);
				int num2 = ((num != 0L) ? CountEqualByteSequence(num, y) : 0);
				CloseNonLeafHeaders(writer, _headerPos, headerPosCount - num2, ref headerPosCount);
				AddNonLeafHeaders(writer, num, _headerPos, ref headerPosCount);
				writer.Write(record.Index, mapBuffer, record.Length, record.DataOffset);
				y = num;
			}
			CloseNonLeafHeaders(writer, _headerPos, headerPosCount, ref headerPosCount);
		}
	}

	private static void AddNonLeafHeaders(RecordWriter writer, ulong key, long[] headerPos, ref int headerPosCount)
	{
		checked
		{
			int num = (7 - headerPosCount) * 8;
			ulong num2;
			while (num >= 0 && (num2 = (key >> num) & 0xFF) != 0L)
			{
				writer.WriteHeader((ushort)num2);
				headerPos[headerPosCount] = writer.Position;
				headerPosCount++;
				num -= 8;
			}
		}
	}

	private static void CloseNonLeafHeaders(RecordWriter writer, long[] headerPos, int closeCount, ref int headerPosCount)
	{
		checked
		{
			while (closeCount > 0)
			{
				headerPosCount--;
				writer.UpdateHeader(headerPos[headerPosCount]);
				closeCount--;
			}
		}
	}

	private static int CountEqualByteSequence(ulong x, ulong y)
	{
		if (x == y)
		{
			return 8;
		}
		int num = 0;
		ulong num2 = x >> 32;
		ulong num3 = y >> 32;
		checked
		{
			if (num2 == num3)
			{
				num += 4;
			}
			else
			{
				x = num2;
				y = num3;
			}
			num2 = x >> 16;
			num3 = y >> 16;
			if (num2 == num3)
			{
				num += 2;
			}
			else
			{
				x = num2;
				y = num3;
			}
			num2 = x >> 8;
			num3 = y >> 8;
			if (num2 == num3)
			{
				num++;
			}
			return num;
		}
	}

	private static ulong ClearLastByte(ulong val)
	{
		if (val == 0L)
		{
			return val;
		}
		int num = 0;
		ulong num2 = val;
		checked
		{
			while ((num2 & 0xFF) == 0L)
			{
				num2 >>= 8;
				num++;
			}
			num2 >>= 8;
			return num2 << (num + 1) * 8;
		}
	}

	public void Reset()
	{
		_hasRoot = false;
	}

	public void Dispose()
	{
		_dataRoot.Dispose();
		_dataKey.Dispose();
		_data.Dispose();
		_dataTmp.Dispose();
	}
}
