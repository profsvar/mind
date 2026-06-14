using System;

namespace Prizma.Device;

public class TcpListeningSocketAcceptedEventArgs : EventArgs
{
	public TcpConnectingSocket ClientSocket;

	public bool ControlTaken;

	public TcpListeningSocketAcceptedEventArgs(TcpConnectingSocket socket)
	{
		ClientSocket = socket;
	}
}
