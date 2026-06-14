using System.Collections;

namespace Prizma.Device.TcpModbus;

public abstract class ServerBackend
{
	public virtual bool CheckSupported(byte functionCode)
	{
		return false;
	}

	public virtual BitArray ReadDiscreteInputs(ushort startAddress, ushort count)
	{
		throw new TcpModbusException(1);
	}

	public virtual BitArray ReadCoils(ushort startAddress, ushort count)
	{
		throw new TcpModbusException(1);
	}

	public virtual void WriteMultipleCoils(ushort startAddress, BitArray bits)
	{
		throw new TcpModbusException(1);
	}

	public virtual void WriteSingleCoil(ushort address, bool value)
	{
		throw new TcpModbusException(1);
	}

	public virtual ushort[] ReadInputRegs(ushort startAddress, byte count)
	{
		throw new TcpModbusException(1);
	}

	public virtual ushort[] ReadHoldingRegs(ushort startAddress, byte count)
	{
		throw new TcpModbusException(1);
	}

	public virtual void WriteMultipleRegs(ushort startAddress, ushort[] regs)
	{
		throw new TcpModbusException(1);
	}

	public virtual void WriteSingleReg(ushort address, ushort value)
	{
		throw new TcpModbusException(1);
	}
}
