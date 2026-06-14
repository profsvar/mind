namespace Prizma.Device.TcpModbus;

internal class ReadInputRegsTransaction : ReadRegsTransaction
{
	public ReadInputRegsTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		_regs = backend.ReadInputRegs(_startAddress, _count);
	}
}
