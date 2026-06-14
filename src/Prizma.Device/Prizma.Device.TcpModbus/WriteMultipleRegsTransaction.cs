using System;

namespace Prizma.Device.TcpModbus;

internal class WriteMultipleRegsTransaction : Transaction
{
	protected ushort _startAddress;

	protected ushort[] _regs;

	public WriteMultipleRegsTransaction(byte[] indication)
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
		int uShort = Server.EndianConverter.GetUShort(Indication, 10);
		checked
		{
			int num = uShort * 2;
			if (Indication.Length != num + 13)
			{
				return 1;
			}
			if (Indication[12] != num || uShort <= 0 || uShort > 123)
			{
				return 3;
			}
			_regs = new ushort[uShort];
			int num2 = 13;
			int num3 = 0;
			while (num3 < uShort)
			{
				_regs[num3] = Server.EndianConverter.GetUShort(Indication, num2);
				num3++;
				num2 += 2;
			}
			return 0;
		}
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		backend.WriteMultipleRegs(_startAddress, _regs);
	}

	protected override byte collectResponse()
	{
		byte[] array = prepareResponse(12);
		Buffer.BlockCopy(Indication, 8, array, 8, 4);
		_response = array;
		return 0;
	}
}
