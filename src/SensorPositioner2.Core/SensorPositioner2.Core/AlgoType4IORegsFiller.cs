using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType4IORegsFiller : RegsFiller
{
	public AlgoType4IORegsFiller(ushort[] regs, int offset, bool replaceNaNTarget)
		: base(regs, offset, replaceNaNTarget)
	{
	}

	public override void FillRegs(ushort transactionId, ushort profileType, Vertex2F point, IAlgoIO algoIO, IModbusCoordinateConverter conv, bool isLicensed)
	{
		_regs[_offset] = transactionId;
		checked
		{
			_regs[_offset + 1] = profileType;
			if (unchecked(algoIO.Type == AlgoTypeIO.AlgoType4IO && isLicensed))
			{
				_ = (AlgoType4IO)algoIO;
				VertexF point2 = conv.GetPoint(point);
				_regs[_offset + 2] = getTargetStatus(point2);
				targetToRegs(point2, _offset + 3);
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
		}
	}
}
