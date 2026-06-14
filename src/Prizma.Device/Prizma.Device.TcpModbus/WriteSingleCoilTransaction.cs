namespace Prizma.Device.TcpModbus;

internal class WriteSingleCoilTransaction : Transaction
{
	protected ushort _address;

	protected bool _value;

	public WriteSingleCoilTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override byte parseParameters()
	{
		if (Indication.Length != 12)
		{
			return 1;
		}
		_address = Server.EndianConverter.GetUShort(Indication, 8);
		switch (Server.EndianConverter.GetUShort(Indication, 10))
		{
		case 0:
			_value = false;
			break;
		case 65280:
			_value = true;
			break;
		default:
			return 3;
		}
		return 0;
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		backend.WriteSingleCoil(_address, _value);
	}
}
