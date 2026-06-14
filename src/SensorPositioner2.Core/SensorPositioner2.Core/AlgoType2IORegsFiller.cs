using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AlgoType2IORegsFiller : RegsFiller
{
	public AlgoType2IORegsFiller(ushort[] regs, int offset, bool replaceNaNTarget)
		: base(regs, offset, replaceNaNTarget)
	{
	}

	public override void FillRegs(ushort transactionId, ushort profileType, Vertex2F point, IAlgoIO algoIO, IModbusCoordinateConverter conv, bool isLicensed)
	{
		_regs[_offset] = transactionId;
		checked
		{
			_regs[_offset + 1] = profileType;
			if (unchecked(algoIO.Type == AlgoTypeIO.AlgoType2IO && isLicensed))
			{
				AlgoType2IO algoType2IO = (AlgoType2IO)algoIO;
				VertexF point2 = conv.GetPoint(point);
				_regs[_offset + 2] = getTargetStatus(point2);
				targetToRegs(point2, _offset + 3);
				TcpModbusHelper.FloatToRegs((float)algoType2IO.Depth, _regs, _offset + 7);
				TcpModbusHelper.FloatToRegs((float)algoType2IO.DistanceToBaseLines, _regs, _offset + 10);
				_regs[_offset + 12] = (ushort)((algoType2IO?.IsAtCenter).GetValueOrDefault() ? 1 : 0);
				FillMultiPassWeldingRegs(algoType2IO.MultiPassWeldingIO);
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
			TcpModbusHelper.FloatNaNToRegs(_regs, _offset + 10);
			_regs[_offset + 12] = 0;
			FillMultiPassWeldingRegs(null);
		}
	}

	private void FillMultiPassWeldingRegs(IMultiPassWeldingIO io)
	{
		checked
		{
			if (io is MultiPassWeldingType1IO io2)
			{
				GetMultiPassIOType1(io2, out var status, out var count, out var position);
				_regs[_offset + 9] = status;
				_regs[_offset + 13] = count;
				_regs[_offset + 14] = position;
			}
			else
			{
				_regs[_offset + 9] = 0;
				_regs[_offset + 13] = 0;
				_regs[_offset + 14] = 0;
			}
		}
	}

	private void GetMultiPassIOType1(MultiPassWeldingType1IO io, out ushort status, out ushort count, out ushort position)
	{
		status = 0;
		checked
		{
			count = (ushort)io.RowCount;
			position = (ushort)io.RowPosition;
			if (count != 1 && position != 0)
			{
				bool flag = false;
				if (position == 1)
				{
					flag = true;
				}
				else if (position != count)
				{
					return;
				}
				flag ^= io.IsInverted;
				status = (ushort)(flag ? 1 : 2);
			}
		}
	}
}
