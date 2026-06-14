using System;
using System.Collections.Generic;
using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class ProfileRecordingParamDecoder : IDisposable
{
	private readonly MemoryStream _stream;

	private readonly RecordReader _reader;

	public ProfileRecordingParamDecoder(IEndianConverter conv)
	{
		_stream = new MemoryStream(16384);
		_reader = new RecordReader(_stream, conv);
	}

	public bool Decode(byte[] buffer, ParamSource target, out Dictionary<ParamType, int> decodedKey)
	{
		if (buffer == null || target == null)
		{
			throw new ArgumentNullException();
		}
		return DecodeInternal(buffer, buffer.Length, target, out decodedKey);
	}

	public bool Decode(byte[] buffer, int length, ParamSource target, out Dictionary<ParamType, int> decodedKey)
	{
		if (buffer == null || target == null)
		{
			throw new ArgumentNullException();
		}
		if (length < 0 || buffer.Length < length)
		{
			throw new ArgumentOutOfRangeException();
		}
		return DecodeInternal(buffer, length, target, out decodedKey);
	}

	private bool DecodeInternal(byte[] buffer, int length, ParamSource target, out Dictionary<ParamType, int> decodedKey)
	{
		if (_stream.Capacity < length)
		{
			_stream.Capacity = length;
		}
		_stream.SetLength(length);
		Buffer.BlockCopy(buffer, 0, _stream.GetBuffer(), 0, length);
		_stream.Seek(0L, SeekOrigin.Begin);
		return target.TryReadFromStream(_reader, length, out decodedKey);
	}

	public void Dispose()
	{
		_stream.Dispose();
	}
}
