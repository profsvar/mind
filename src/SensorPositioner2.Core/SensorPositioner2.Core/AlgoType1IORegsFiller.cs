using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType1IORegsFiller : RegsFiller
{
	public AlgoType1IORegsFiller(ushort[] regs, int offset, bool replaceNaNTarget)
		: base(regs, offset, replaceNaNTarget)
	{
	}

	public override void FillRegs(ushort transactionId, ushort profileType, Vertex2F point, IAlgoIO algoIO, IModbusCoordinateConverter conv, bool isLicensed)
	{
		_regs[_offset] = transactionId;
		checked
		{
			_regs[_offset + 1] = profileType;
			if (algoIO.Type == AlgoTypeIO.AlgoType1IO)
			{
				AlgoType1IO algoType1IO = (AlgoType1IO)algoIO;
				_regs[_offset + 3] = (ushort)algoType1IO.LocationType;
				if (isLicensed)
				{
					VertexF point2 = conv.GetPoint(point);
					_regs[_offset + 2] = getTargetStatus(point2);
					targetToRegs(point2, _offset + 4);
					vertexToRegs(conv.GetPoint(algoType1IO.LeftPoint), _offset + 8);
					vertexToRegs(conv.GetPoint(algoType1IO.RightPoint), _offset + 12);
				}
				else
				{
					FillDefault();
				}
			}
			else
			{
				_regs[_offset + 3] = 0;
				FillDefault();
			}
		}
	}

	public override void FillDefault()
	{
		checked
		{
			_regs[_offset + 2] = 0;
			invalidTargetToRegs(_offset + 4);
			invalidVertexToRegs(_offset + 8);
			invalidVertexToRegs(_offset + 12);
		}
	}
}
