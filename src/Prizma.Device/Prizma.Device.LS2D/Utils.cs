using System;
using System.Collections.Generic;
using System.Text;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal static class Utils
{
	public const int InvalidRawSensor = 65536;

	public static string GetZeroTermString(byte[] data, int offset, int count)
	{
		checked
		{
			int num = offset + count;
			int i;
			for (i = offset; i < num && data[i] != 0; i++)
			{
			}
			return Encoding.ASCII.GetString(data, offset, i - offset);
		}
	}

	public static double GetBinCodeCoeff(byte dot)
	{
		return 1.0 / Math.Pow(2.0, (int)dot);
	}

	public static ushort BinToURawSensor(byte[] data, int offset)
	{
		return Device.EndianConv.GetUShort(data, offset);
	}

	public static short BinToRawSensor(byte[] data, int offset)
	{
		return Device.EndianConv.GetShort(data, offset);
	}

	public static double BinToUNumber(byte[] data, int offset, double coeff)
	{
		return (double)(int)BinToURawSensor(data, offset) * coeff;
	}

	public static double BinToNumber(byte[] data, int offset, double coeff)
	{
		return (double)BinToRawSensor(data, offset) * coeff;
	}

	public static Vertex BinToRawPoint(byte[] data, int offset)
	{
		return new Vertex(BinToURawSensor(data, offset), BinToRawSensor(data, checked(offset + 2)));
	}

	public static Vertex2F RawPointToPoint(Vertex v, double coeff)
	{
		return new Vertex2F((double)v.X * coeff, (double)v.Y * coeff);
	}

	public static List<Vertex2F> ParseSensorPoints(byte[] data, int offset, int count, double coeff)
	{
		int num = count >> 2;
		List<Vertex2F> list = new List<Vertex2F>(num);
		int num2 = 0;
		checked
		{
			while (num2 < num)
			{
				Vertex2F item = ((data[offset] == byte.MaxValue) ? Vertex2F.Invalid : RawPointToPoint(BinToRawPoint(data, offset), coeff));
				list.Add(item);
				num2++;
				offset += 4;
			}
			return list;
		}
	}

	private static List<Vertex2F> ParseSensorPoints(byte[] data, int offset, int count, double coeff, bool[] invalidStatus, out List<Vertex> rawSensor)
	{
		int num = count >> 2;
		int num2 = num % 64;
		checked
		{
			num2 = ((num2 == 0) ? num : (num + 64 - num2));
			rawSensor = new List<Vertex>(num2);
			List<Vertex2F> list = new List<Vertex2F>(num);
			Vertex vertex = new Vertex(65536, 65536);
			bool flag = invalidStatus != null;
			int num3 = 0;
			while (num3 < num)
			{
				Vertex vertex2;
				if (data[offset] != byte.MaxValue)
				{
					vertex2 = BinToRawPoint(data, offset);
					list.Add(RawPointToPoint(vertex2, coeff));
				}
				else
				{
					vertex2 = vertex;
					if (flag)
					{
						invalidStatus[num3] = true;
					}
				}
				rawSensor.Add(vertex2);
				num3++;
				offset += 4;
			}
			return list;
		}
	}

	private static List<Vertex2F> ParseSensorPixels(byte[] data, int offset, int count, int fromRow, bool[] invalidStatus)
	{
		int num = count >> 2;
		List<Vertex2F> list = new List<Vertex2F>(num);
		int num2 = fromRow;
		double coeff = 1.0 / 32.0;
		bool flag = invalidStatus != null;
		int num3 = offset;
		int num4 = 0;
		checked
		{
			while (num4 < num)
			{
				if (data[num3] != 0 || data[num3 + 1] != 0)
				{
					double x = BinToUNumber(data, num3, coeff);
					list.Add(new Vertex2F(x, num2));
				}
				else if (flag)
				{
					invalidStatus[num4] = true;
				}
				num2++;
				num4++;
				num3 += 4;
			}
			return list;
		}
	}

	private static List<byte> ParseSignalStrength(byte[] data, int offset, int count, bool[] invalidStatus)
	{
		List<byte> list = new List<byte>(count);
		int num = 0;
		checked
		{
			while (num < count)
			{
				if (!invalidStatus[num])
				{
					list.Add(data[offset]);
				}
				num++;
				offset++;
			}
			return list;
		}
	}

	private static LS2DProfile.ExtHeader ParseExtendedHeader(byte[] data, int offset)
	{
		return new LS2DProfile.ExtHeader(BinToURawSensor(data, checked(offset + 12)));
	}

	public static bool UnpackProfileData(byte[] data, double coeff, RectangleInt videoFrameRegion, bool enableSignalStrength, out LS2DProfile profile)
	{
		int val = 1024;
		int num;
		bool flag;
		int offset;
		int offset2;
		if (data.Length == 4104)
		{
			num = 8;
			flag = false;
			offset = 0;
			offset2 = 0;
			enableSignalStrength = false;
		}
		else
		{
			if (data.Length != 5160)
			{
				profile = default(LS2DProfile);
				return false;
			}
			num = 40;
			flag = true;
			offset = 8;
			offset2 = 4136;
		}
		List<Vertex> rawSensor = null;
		List<byte> signalStrength = null;
		int @int = Device.EndianConv.GetInt(data, 0);
		int int2 = Device.EndianConv.GetInt(data, 4);
		val = Math.Min(val, videoFrameRegion.Height);
		checked
		{
			int num2 = val * 4;
			bool? isCalibrated;
			List<Vertex2F> points;
			if (val > 0)
			{
				bool[] invalidStatus = (enableSignalStrength ? new bool[val] : null);
				if (BinToRawSensor(data, num + 2) == 0 && BinToRawSensor(data, num + num2 - 2) == 0)
				{
					isCalibrated = false;
					points = ParseSensorPixels(data, num, num2, videoFrameRegion.Y, invalidStatus);
				}
				else
				{
					isCalibrated = true;
					points = ParseSensorPoints(data, num, num2, coeff, invalidStatus, out rawSensor);
				}
				if (enableSignalStrength)
				{
					signalStrength = ParseSignalStrength(data, offset2, val, invalidStatus);
				}
			}
			else
			{
				points = new List<Vertex2F>();
				isCalibrated = null;
			}
			LS2DProfile.ExtHeader extendedHeader = (flag ? ParseExtendedHeader(data, offset) : default(LS2DProfile.ExtHeader));
			profile = new LS2DProfile(points, @int, int2, isCalibrated, signalStrength, rawSensor, extendedHeader);
			return true;
		}
	}

	public static ushort[] ParseSpecialRegs(byte[] data, int offset)
	{
		ushort[] array = new ushort[8];
		int num = 0;
		checked
		{
			while (num < 8)
			{
				array[num] = BinToURawSensor(data, offset);
				num++;
				offset += 2;
			}
			return array;
		}
	}

	public static RectangleInt ParseVideoFrameRegion(byte[] data, int offset)
	{
		return checked(new VideoFrameRegion(data[offset], data[offset + 1], BinToURawSensor(data, offset + 2), BinToURawSensor(data, offset + 4))).Region;
	}

	public static MotorPCBState ParseMotorPCBState(byte[] data, int offset)
	{
		checked
		{
			int @int = Device.EndianConv.GetInt(data, offset + 8);
			byte num = data[offset + 12];
			byte b = data[offset + 13];
			bool swIn = (num & 0x80) != 0;
			bool swA = (num & 1) != 0;
			bool swB = (num & 2) != 0;
			bool isRunning = (b & 0x20) != 0;
			int int2 = Device.EndianConv.GetInt(data, offset + 14);
			int int3 = Device.EndianConv.GetInt(data, offset + 26);
			bool mark = (b & 4) != 0;
			int int4 = Device.EndianConv.GetInt(data, offset + 30);
			MotorState motor1State = new MotorState(int2, int3, int4, swA, swB, isRunning, mark);
			swA = (num & 4) != 0;
			swB = (num & 8) != 0;
			isRunning = (b & 0x10) != 0;
			int2 = Device.EndianConv.GetInt(data, offset + 18);
			int3 = Device.EndianConv.GetInt(data, offset + 34);
			mark = (b & 2) != 0;
			int4 = Device.EndianConv.GetInt(data, offset + 38);
			MotorState motor2State = new MotorState(int2, int3, int4, swA, swB, isRunning, mark);
			swA = (num & 0x10) != 0;
			swB = (num & 0x20) != 0;
			isRunning = (b & 8) != 0;
			int2 = Device.EndianConv.GetInt(data, offset + 22);
			int3 = Device.EndianConv.GetInt(data, offset + 42);
			mark = (b & 1) != 0;
			int4 = Device.EndianConv.GetInt(data, offset + 46);
			MotorState motor3State = new MotorState(int2, int3, int4, swA, swB, isRunning, mark);
			return new MotorPCBState(@int, motor1State, motor2State, motor3State, swIn);
		}
	}

	public static int Parse3ByteInt(byte[] data, int offset)
	{
		checked
		{
			int offset2;
			int num;
			if (Device.EndianConv.IsLittleEndian)
			{
				offset2 = offset;
				num = data[offset + 2];
			}
			else
			{
				offset2 = offset + 1;
				num = data[offset];
			}
			int uShort = Device.EndianConv.GetUShort(data, offset2);
			return (num << 16) | uShort;
		}
	}
}
