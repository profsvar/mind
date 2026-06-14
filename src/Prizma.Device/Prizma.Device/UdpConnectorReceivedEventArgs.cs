using System;
using System.Net;

namespace Prizma.Device;

public class UdpConnectorReceivedEventArgs : EventArgs
{
	public byte[] ReceivedData;

	public IPEndPoint RemoteIPEndPoint;

	public UdpConnectorReceivedEventArgs()
	{
	}

	public UdpConnectorReceivedEventArgs(byte[] receivedData, IPEndPoint remoteIPEndPoint)
	{
		ReceivedData = receivedData;
		RemoteIPEndPoint = remoteIPEndPoint;
	}
}
