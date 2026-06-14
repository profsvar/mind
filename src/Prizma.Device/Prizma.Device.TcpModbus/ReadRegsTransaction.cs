namespace Prizma.Device.TcpModbus;

internal class ReadRegsTransaction : Transaction
{
	protected ushort _startAddress;

	protected byte _count;

	protected ushort[] _regs;

	public ReadRegsTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override byte parseParameters()
	{
		if (Indication.Length != 12)
		{
			return 1;
		}
		_startAddress = Server.EndianConverter.GetUShort(Indication, 8);
		ushort uShort = Server.EndianConverter.GetUShort(Indication, 10);
		if (uShort <= 0 || uShort > 125)
		{
			return 3;
		}
		_count = checked((byte)uShort);
		return 0;
	}

	protected override byte collectResponse()
	{
		if (_regs == null || _regs.Length != _count)
		{
			return 4;
		}
		checked
		{
			int num = 2 * _count;
			byte[] array = prepareResponse(9 + num);
			array[8] = (byte)num;
			int num2 = 9;
			for (int i = 0; i < _count; i++)
			{
				Server.EndianConverter.Convert(_regs[i], array, num2);
				num2 += 2;
			}
			_response = array;
			return 0;
		}
	}
}
