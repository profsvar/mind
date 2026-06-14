using System;
using System.Runtime.InteropServices;
using Prizma.Device.TcpModbus;

namespace SensorPositioner2.Core;

internal static class TcpModbusHelper
{
	[StructLayout(LayoutKind.Explicit, Pack = 1)]
	private struct FloatRegs
	{
		[FieldOffset(0)]
		private readonly float _fValue;

		[FieldOffset(0)]
		private readonly ushort _r1;

		[FieldOffset(2)]
		private readonly ushort _r2;

		public float FloatValue => _fValue;

		public ushort R1 => _r1;

		public ushort R2 => _r2;

		public FloatRegs(float value)
		{
			this = default(FloatRegs);
			_fValue = value;
		}

		public FloatRegs(ushort r1, ushort r2)
		{
			this = default(FloatRegs);
			_r1 = r1;
			_r2 = r2;
		}
	}

	private static readonly bool _endianessMismatch;

	private static readonly ushort _floatNaN1;

	private static readonly ushort _floatNaN2;

	static TcpModbusHelper()
	{
		_endianessMismatch = BitConverter.IsLittleEndian != Server.EndianConverter.IsLittleEndian;
		FloatToRegs(float.NaN, out _floatNaN1, out _floatNaN2);
	}

	public static void FloatToRegs(float value, out ushort r1, out ushort r2)
	{
		FloatRegs floatRegs = new FloatRegs(value);
		if (_endianessMismatch)
		{
			r1 = floatRegs.R2;
			r2 = floatRegs.R1;
		}
		else
		{
			r1 = floatRegs.R1;
			r2 = floatRegs.R2;
		}
	}

	public static void FloatToRegs(float value, ushort[] regs, int offset)
	{
		FloatToRegs(value, out var r, out var r2);
		regs[offset] = r;
		regs[checked(offset + 1)] = r2;
	}

	public static void FloatNaNToRegs(out ushort r1, out ushort r2)
	{
		r1 = _floatNaN1;
		r2 = _floatNaN2;
	}

	public static void FloatNaNToRegs(ushort[] regs, int offset)
	{
		regs[offset] = _floatNaN1;
		regs[checked(offset + 1)] = _floatNaN2;
	}

	public static float RegsToFloat(ushort[] regs, int offset)
	{
		if (regs == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset < 0 || offset >= regs.Length - 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			ushort r;
			ushort r2;
			if (_endianessMismatch)
			{
				r = regs[offset];
				r2 = regs[offset + 1];
			}
			else
			{
				r2 = regs[offset];
				r = regs[offset + 1];
			}
			return new FloatRegs(r2, r).FloatValue;
		}
	}
}
