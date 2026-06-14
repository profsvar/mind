namespace Prizma.Device.TcpModbus;

internal class ReadDiscreteInputsTransaction : ReadBitsTransaction
{
	public ReadDiscreteInputsTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		_bits = backend.ReadDiscreteInputs(_startAddress, _count);
	}
}
