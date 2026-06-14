using System.Collections;

namespace Prizma.Device.TcpModbus;

internal class ReadBitsTransaction : Transaction
{
	protected ushort _startAddress;

	protected ushort _count;

	protected BitArray _bits;

	public ReadBitsTransaction(byte[] indication)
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
		_count = Server.EndianConverter.GetUShort(Indication, 10);
		if (_count <= 0 || _count > 2000)
		{
			return 3;
		}
		return 0;
	}

	protected override byte collectResponse()
	{
		if (_bits == null || _bits.Count != _count)
		{
			return 4;
		}
		int num = Util.BytesPerBits(_count);
		checked
		{
			byte[] array = prepareResponse(9 + num);
			array[8] = (byte)num;
			_bits.CopyTo(array, 9);
			_response = array;
			return 0;
		}
	}
}
