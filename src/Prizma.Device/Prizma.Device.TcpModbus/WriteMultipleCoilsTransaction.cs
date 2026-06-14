using System;
using System.Collections;
using Prizma.Base;

namespace Prizma.Device.TcpModbus;

internal class WriteMultipleCoilsTransaction : Transaction
{
	protected ushort _startAddress;

	protected ushort _count;

	protected BitArray _bits;

	public WriteMultipleCoilsTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override byte parseParameters()
	{
		if (Indication.Length < 13)
		{
			return 1;
		}
		_startAddress = Server.EndianConverter.GetUShort(Indication, 8);
		_count = Server.EndianConverter.GetUShort(Indication, 10);
		int num = Util.BytesPerBits(_count);
		if (Indication.Length != checked(num + 13))
		{
			return 1;
		}
		if (Indication[12] != num || _count <= 0 || _count > 1968)
		{
			return 3;
		}
		byte[] bytes = ArrayHelper.ArrayCopy(Indication, 13, num);
		_bits = new BitArray(bytes);
		_bits.Length = _count;
		return 0;
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		backend.WriteMultipleCoils(_startAddress, _bits);
	}

	protected override byte collectResponse()
	{
		byte[] array = prepareResponse(12);
		Buffer.BlockCopy(Indication, 8, array, 8, 4);
		_response = array;
		return 0;
	}
}
