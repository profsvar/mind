using System;
using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class RecordWriter
{
	private const int HeaderLength = 6;

	private readonly Stream _stream;

	private readonly IEndianConverter _conv;

	private readonly byte[] _header;

	private readonly byte[] _buffer;

	public IEndianConverter EndianConverter => _conv;

	public long Position => _stream.Position;

	public Stream WriterStream => _stream;

	public RecordWriter(Stream stream, IEndianConverter conv)
	{
		if (stream == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		if (!stream.CanWrite || !stream.CanSeek)
		{
			throw new InvalidOperationException();
		}
		_stream = stream;
		_conv = conv;
		_header = new byte[6];
		conv.Convert(-2, _header, 2);
		_buffer = new byte[7];
	}

	public void Write(ushort index, byte[] data)
	{
		int len = ((data == null) ? (-1) : data.Length);
		WriteInternal(index, data, 0, len);
	}

	public void Write(ushort index, byte[] data, int len, int offset = 0)
	{
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		if (len < 0 || offset < 0 || checked(offset + len) > data.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		WriteInternal(index, data, offset, len);
	}

	private void WriteInternal(ushort index, byte[] data, int offset, int len)
	{
		index = (ushort)(index | 0x8000u);
		_conv.Convert(index, _buffer, 0);
		_conv.Convert(len, _buffer, 2);
		_stream.Write(_buffer, 0, 6);
		if (len > 0)
		{
			_stream.Write(data, offset, len);
		}
	}

	public void Write(ushort index, byte data)
	{
		index = (ushort)(index | 0x8000u);
		_conv.Convert(index, _buffer, 0);
		_conv.Convert(1, _buffer, 2);
		_buffer[6] = data;
		_stream.Write(_buffer, 0, 7);
	}

	public void Write<T>(ushort index, IRecordable<T> recordable)
	{
		WriteHeader(index);
		long position = Position;
		recordable.WriteToStream(this);
		UpdateHeader(position);
	}

	public void WriteHeader(ushort index, bool leafFlag = false)
	{
		if (leafFlag)
		{
			index = (ushort)(index | 0x8000u);
		}
		_conv.Convert(index, _header, 0);
		_stream.Write(_header, 0, 6);
	}

	public void UpdateHeader(long startPosition)
	{
		long position = Position;
		if (startPosition > position)
		{
			throw new ArgumentOutOfRangeException();
		}
		checked
		{
			int v = (int)(position - startPosition);
			startPosition -= 4;
			_stream.Seek(startPosition, SeekOrigin.Begin);
			_conv.Convert(v, _buffer, 0);
			_stream.Write(_buffer, 0, 4);
			_stream.Seek(position, SeekOrigin.Begin);
		}
	}
}
