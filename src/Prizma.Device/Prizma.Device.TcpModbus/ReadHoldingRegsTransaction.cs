namespace Prizma.Device.TcpModbus;

internal class ReadHoldingRegsTransaction : ReadRegsTransaction
{
	public ReadHoldingRegsTransaction(byte[] indication)
		: base(indication)
	{
	}

	protected override void invokeBackendMethod(ServerBackend backend)
	{
		_regs = backend.ReadHoldingRegs(_startAddress, _count);
	}
}
