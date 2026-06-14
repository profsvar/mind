using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType7IORegsFiller : RegsFiller
{
	public AlgoType7IORegsFiller(ushort[] regs, int offset, bool replaceNaNTarget)
		: base(regs, offset, replaceNaNTarget)
	{
	}

	public override void FillRegs(ushort transactionId, ushort profileType, Vertex2F point, IAlgoIO algoIO, IModbusCoordinateConverter conv, bool isLicensed)
	{
		_regs[_offset] = transactionId;
		checked
		{
			_regs[_offset + 1] = profileType;
			if (unchecked(algoIO.Type == AlgoTypeIO.AlgoType7IO && isLicensed))
			{
				AlgoType7IO obj = (AlgoType7IO)algoIO;
				VertexF point2 = conv.GetPoint(point);
				_regs[_offset + 2] = getTargetStatus(point2);
				targetToRegs(point2, _offset + 3);
				TcpModbusHelper.FloatToRegs((float)obj.WeldableWidth, _regs, _offset + 7);
			}
			else
			{
				FillDefault();
			}
		}
	}

	public override void FillDefault()
	{
		checked
		{
			_regs[_offset + 2] = 0;
			invalidTargetToRegs(_offset + 3);
			TcpModbusHelper.FloatNaNToRegs(_regs, _offset + 7);
		}
	}
}
