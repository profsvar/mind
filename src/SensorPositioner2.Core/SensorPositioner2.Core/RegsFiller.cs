using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class RegsFiller
{
	private const float NaNReplacement = 0f;

	protected readonly ushort[] _regs;

	protected readonly int _offset;

	protected readonly bool _replaceNaNTarget;

	public RegsFiller(ushort[] regs, int offset, bool replaceNaNTarget)
	{
		if (regs == null)
		{
			throw new ArgumentNullException();
		}
		if (offset < 0 || offset >= regs.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		_regs = regs;
		_offset = offset;
		_replaceNaNTarget = replaceNaNTarget;
	}

	public abstract void FillRegs(ushort transactionID, ushort profileType, Vertex2F point, IAlgoIO algoIO, IModbusCoordinateConverter conv, bool isLicensed);

	public abstract void FillDefault();

	protected virtual void vertexToRegs(VertexF v, int offset)
	{
		TcpModbusHelper.FloatToRegs(v.X, _regs, offset);
		TcpModbusHelper.FloatToRegs(v.Y, _regs, checked(offset + 2));
	}

	protected virtual void invalidVertexToRegs(int offset)
	{
		TcpModbusHelper.FloatNaNToRegs(_regs, offset);
		TcpModbusHelper.FloatNaNToRegs(_regs, checked(offset + 2));
	}

	protected virtual void targetToRegs(VertexF v, int offset)
	{
		if (_replaceNaNTarget)
		{
			TcpModbusHelper.FloatToRegs(FloatHelper.IsNumber(v.X) ? v.X : 0f, _regs, offset);
			TcpModbusHelper.FloatToRegs(FloatHelper.IsNumber(v.Y) ? v.Y : 0f, _regs, checked(offset + 2));
		}
		else
		{
			vertexToRegs(v, offset);
		}
	}

	protected virtual void invalidTargetToRegs(int offset)
	{
		checked
		{
			if (_replaceNaNTarget)
			{
				TcpModbusHelper.FloatToRegs(0f, _regs, offset);
				TcpModbusHelper.FloatToRegs(0f, _regs, offset + 2);
			}
			else
			{
				TcpModbusHelper.FloatNaNToRegs(_regs, offset);
				TcpModbusHelper.FloatNaNToRegs(_regs, offset + 2);
			}
		}
	}

	protected virtual ushort getTargetStatus(VertexF v)
	{
		int num = 0;
		if (FloatHelper.IsNumber(v.X))
		{
			num = 1;
		}
		if (FloatHelper.IsNumber(v.Y))
		{
			num |= 2;
		}
		return checked((ushort)num);
	}
}
