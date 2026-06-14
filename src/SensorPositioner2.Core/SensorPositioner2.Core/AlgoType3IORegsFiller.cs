using System;
using Prizma.Base;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class AlgoType3IORegsFiller : RegsFiller
{
	public AlgoType3IORegsFiller(ushort[] regs, int offset, bool replaceNaNTarget)
		: base(regs, offset, replaceNaNTarget)
	{
	}

	public override void FillRegs(ushort transactionId, ushort profileType, Vertex2F point, IAlgoIO algoIO, IModbusCoordinateConverter conv, bool isLicensed)
	{
		_regs[_offset] = transactionId;
		checked
		{
			_regs[_offset + 1] = profileType;
			if (unchecked(algoIO.Type == AlgoTypeIO.AlgoType3IO && isLicensed))
			{
				AlgoType3IO obj = (AlgoType3IO)algoIO;
				VertexF point2 = conv.GetPoint(point);
				_regs[_offset + 2] = getTargetStatus(point2);
				targetToRegs(point2, _offset + 3);
				TcpModbusHelper.FloatToRegs((float)obj.DistanceToBaseLine, _regs, _offset + 7);
				TcpModbusHelper.FloatToRegs(calcBaseLineAngle(obj.BaseLine), _regs, _offset + 9);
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
			TcpModbusHelper.FloatNaNToRegs(_regs, _offset + 9);
		}
	}

	private static float calcBaseLineAngle(Line line)
	{
		if (line == null)
		{
			return float.NaN;
		}
		Vertex2F v = new Vertex2F(1.0, 0.0);
		Vertex2F vertex2F = line.Direction.Normalize();
		if (vertex2F.Y < 0.0)
		{
			vertex2F = vertex2F.Negate();
		}
		return (float)(Math.Acos(Utils.Clamp(vertex2F.DotProduct(v), -1.0, 1.0)) * (180.0 / Math.PI));
	}
}
