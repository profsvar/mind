using System;
using Prizma.Base;

namespace Prizma.Device.TcpModbus;

internal class Transaction
{
	protected byte[] _response;

	public virtual byte[] Indication { get; protected set; }

	public virtual byte[] Response => _response;

	public virtual int TransactionID { get; protected set; }

	public Transaction(byte[] indication)
	{
		Indication = indication;
		TransactionID = Server.EndianConverter.GetUShort(indication, 0);
	}

	public virtual void Run(ServerBackend backend)
	{
		byte b = checked((byte)((!backend.CheckSupported(Indication[7])) ? 1 : 0));
		if (b == 0)
		{
			b = parseParameters();
			if (b == 0)
			{
				try
				{
					invokeBackendMethod(backend);
					b = collectResponse();
				}
				catch (TcpModbusException ex)
				{
					b = ex.ErrorCode;
				}
				catch
				{
					b = 4;
				}
			}
		}
		if (b != 0)
		{
			SetExceptionResponse(b);
		}
	}

	protected virtual byte parseParameters()
	{
		return 0;
	}

	protected virtual void invokeBackendMethod(ServerBackend backend)
	{
	}

	protected virtual byte collectResponse()
	{
		_response = ArrayHelper.ArrayCopy(Indication);
		return 0;
	}

	public virtual void SetExceptionResponse(byte exceptionCode)
	{
		_response = getExceptionResponse(exceptionCode);
	}

	protected virtual byte[] getExceptionResponse(byte exceptionCode)
	{
		byte[] array = prepareResponse(9);
		array[7] |= 128;
		array[8] = exceptionCode;
		return array;
	}

	protected virtual byte[] prepareResponse(int responseLength)
	{
		byte[] array = new byte[responseLength];
		Buffer.BlockCopy(Indication, 0, array, 0, 8);
		Server.EndianConverter.Convert(checked((ushort)(responseLength - 6)), array, 4);
		return array;
	}
}
