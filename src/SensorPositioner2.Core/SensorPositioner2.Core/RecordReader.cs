using System;
using System.Collections.Generic;
using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class RecordReader
{
	private const int HeaderLength = 6;

	private const int BufferLength = 4096;

	private readonly Stream _stream;

	private readonly IEndianConverter _conv;

	private readonly byte[] _buffer;

	public IEndianConverter EndianConverter => _conv;

	public Stream ReaderStream => _stream;

	public RecordReader(Stream stream, IEndianConverter conv)
	{
		if (stream == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		_stream = stream;
		_conv = conv;
		_buffer = new byte[4096];
	}

	public Record GetRootRecord()
	{
		return ReadFileRecord();
	}

	public IEnumerable<Record> GetRecords(int bytes)
	{
		if (bytes < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		checked
		{
			while (bytes > 0)
			{
				if (bytes < 6)
				{
					throw new RecordFormatException();
				}
				Record record = ReadFileRecord();
				bytes -= 6;
				if (record.Length > 0)
				{
					if (bytes < record.Length)
					{
						throw new RecordFormatException();
					}
					bytes -= record.Length;
				}
				yield return record;
			}
		}
	}

	public byte[] Read(int bytes)
	{
		if (bytes < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		byte[] array = new byte[bytes];
		read(bytes, array);
		return array;
	}

	public void Read(int bytes, byte[] buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		if (bytes < 0 || bytes > buffer.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		read(bytes, buffer);
	}

	public byte Read()
	{
		int num = _stream.ReadByte();
		if (num == -1)
		{
			throw new RecordFormatException();
		}
		return checked((byte)num);
	}

	private void read(int bytes, byte[] data)
	{
		int num = 0;
		checked
		{
			while (bytes > 0)
			{
				int num2 = _stream.Read(data, num, bytes);
				if (num2 == 0)
				{
					throw new RecordFormatException();
				}
				bytes -= num2;
				num += num2;
			}
		}
	}

	private Record ReadFileRecord()
	{
		int num = checked((int)_stream.Position);
		read(6, _buffer);
		int @int = _conv.GetInt(_buffer, 2);
		if (@int < -1)
		{
			throw new RecordFormatException();
		}
		ushort uShort = _conv.GetUShort(_buffer, 0);
		bool isLeafRecord = (uShort & 0x8000) != 0;
		return new Record((ushort)(uShort & 0x7FFFu), isLeafRecord, num, checked(num + 6), @int);
	}

	public void Skip(int bytes)
	{
		if (bytes < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		while (bytes > 0)
		{
			int num = Math.Min(bytes, 4096);
			read(num, _buffer);
			bytes = checked(bytes - num);
		}
	}
}
