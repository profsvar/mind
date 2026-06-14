using System;

namespace Prizma.Device;

public class TcpConnectingSocketReceivedEventArgs : EventArgs
{
	public byte[] ReceivedData;

	public TcpConnectingSocketReceivedEventArgs()
	{
	}

	public TcpConnectingSocketReceivedEventArgs(byte[] receivedData)
	{
		ReceivedData = receivedData;
	}
}
