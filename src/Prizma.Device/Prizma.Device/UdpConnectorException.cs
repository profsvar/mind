using System;

namespace Prizma.Device;

public class UdpConnectorException : Exception
{
	public UdpConnectorException()
	{
	}

	public UdpConnectorException(string message)
		: base(message)
	{
	}

	public UdpConnectorException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
