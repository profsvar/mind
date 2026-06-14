using System;

namespace Prizma.Device.TcpModbus;

public class TcpModbusException : Exception
{
	public byte ErrorCode { get; set; }

	public TcpModbusException(byte errorCode)
	{
		ErrorCode = errorCode;
	}
}
