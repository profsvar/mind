using System;

namespace Prizma.Device;

public class TcpSocketException : Exception
{
	public TcpSocketException()
	{
	}

	public TcpSocketException(string message)
		: base(message)
	{
	}

	public TcpSocketException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
