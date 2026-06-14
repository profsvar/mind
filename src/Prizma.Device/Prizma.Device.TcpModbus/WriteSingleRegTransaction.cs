namespace Prizma.Device.TcpModbus;

internal class WriteSingleRegTransaction : Transaction
{
	protected ushort _address;

	protected ushort _value;

	public WriteSingleRegTransaction(byte[] indication)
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
		_value = Server.EndianConverter.GetUShort(Indication, 10);
		return 0;
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		backend.WriteSingleReg(_address, _value);
	}
}
