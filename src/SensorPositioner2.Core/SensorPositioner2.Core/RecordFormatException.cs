using System;

namespace SensorPositioner2.Core;

internal class RecordFormatException : FormatException
{
	public RecordFormatException()
	{
	}

	public RecordFormatException(string message)
		: base(message)
	{
	}

	public RecordFormatException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
