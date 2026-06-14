using System;
using System.Net;

namespace Prizma.Device.LS2D;

internal static class UdpConnectorCreator
{
	public static UdpConnector CreateNew(IPEndPoint endPoint, int recvBufferSize = -1, bool startReceiveAsync = true)
	{
		if (endPoint == null)
		{
			throw new ArgumentNullException();
		}
		UdpConnector udpConnector = null;
		try
		{
			udpConnector = new UdpConnector(endPoint);
			if (recvBufferSize >= 0)
			{
				udpConnector.SetReceiveBufferSize(recvBufferSize);
			}
			if (startReceiveAsync)
			{
				udpConnector.ReceiveAsync();
			}
			return udpConnector;
		}
		catch (UdpConnectorException)
		{
			udpConnector?.Dispose();
			throw;
		}
	}
}
