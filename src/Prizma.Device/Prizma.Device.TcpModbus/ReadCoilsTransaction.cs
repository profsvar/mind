namespace Prizma.Device.TcpModbus;

internal class ReadCoilsTransaction : ReadBitsTransaction
{
	public ReadCoilsTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		_bits = backend.ReadCoils(_startAddress, _count);
	}
}
