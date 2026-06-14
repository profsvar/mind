using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LineDetectorParam : IRecordable, IRecordable<int>
{
	public const int TypeKey = 1;

	public const int MaxWidthKey = 2;

	public const int LineIntensityKey = 4;

	public const int NumOfPassesKey = 8;

	public const int LastPassWidthKey = 16;

	public const int OrientationKey = 32;

	public JointWithoutSpaceLine Type;

	public int MaxWidth;

	public double LineIntensity;

	public int NumOfPasses;

	public int LastPassWidth;

	public Orientation Orientation;

	public int Refs { get; set; }

	public LineDetectorParam(JointWithoutSpaceLine type, int maxWidth, double lineIntensity, int numOfPasses, int lastPassWidth, Orientation orientation)
	{
		if (!ValidateType(type) || !ValidateWidth(maxWidth) || !ValidateLineIntensity(lineIntensity) || !ValidateNumOfPasses(numOfPasses) || !ValidateWidth(lastPassWidth) || !ValidateOrientation(orientation))
		{
			throw new ArgumentOutOfRangeException();
		}
		Type = type;
		MaxWidth = maxWidth;
		LineIntensity = lineIntensity;
		NumOfPasses = numOfPasses;
		LastPassWidth = lastPassWidth;
		Orientation = orientation;
	}

	public LineDetectorParam(LineDetectorParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Type = otherInstance.Type;
		MaxWidth = otherInstance.MaxWidth;
		LineIntensity = otherInstance.LineIntensity;
		NumOfPasses = otherInstance.NumOfPasses;
		LastPassWidth = otherInstance.LastPassWidth;
		Orientation = otherInstance.Orientation;
	}

	public bool CheckUpdateType(JointWithoutSpaceLine val)
	{
		if (!ValidateType(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Type == val;
	}

	public bool CheckUpdateMaxWidth(int val)
	{
		if (!ValidateWidth(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return MaxWidth == val;
	}

	public bool CheckUpdateLineIntensity(double val)
	{
		if (!ValidateLineIntensity(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return LineIntensity == val;
	}

	public bool CheckUpdateNumOfPasses(int val)
	{
		if (!ValidateNumOfPasses(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return NumOfPasses == val;
	}

	public bool CheckUpdateLastPassWidth(int val)
	{
		if (!ValidateWidth(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return LastPassWidth == val;
	}

	public bool CheckUpdateOrientation(Orientation val)
	{
		if (!ValidateOrientation(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Orientation == val;
	}

	private static bool ValidateType(JointWithoutSpaceLine val)
	{
		return Enum.IsDefined(typeof(JointWithoutSpaceLine), val);
	}

	private static bool ValidateWidth(int val)
	{
		if (val >= 3)
		{
			return val <= 1024;
		}
		return false;
	}

	private static bool ValidateLineIntensity(double val)
	{
		if (val >= 0.0)
		{
			return val <= 1.0;
		}
		return false;
	}

	private static bool ValidateNumOfPasses(int numOfPasses)
	{
		if (numOfPasses >= 1)
		{
			return numOfPasses <= 100;
		}
		return false;
	}

	private static bool ValidateOrientation(Orientation val)
	{
		if (val >= Orientation.Vertical)
		{
			return val <= Orientation.Horizontal;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert((int)Type, array, 0);
		recordWriter.Write(1, array, 4);
		recordWriter.EndianConverter.Convert(MaxWidth, array, 0);
		recordWriter.Write(2, array, 4);
		recordWriter.EndianConverter.Convert(LineIntensity, array, 0);
		recordWriter.Write(3, array, 8);
		recordWriter.EndianConverter.Convert(NumOfPasses, array, 0);
		recordWriter.Write(4, array, 4);
		recordWriter.EndianConverter.Convert(LastPassWidth, array, 0);
		recordWriter.Write(5, array, 4);
		recordWriter.EndianConverter.Convert((int)Orientation, array, 0);
		recordWriter.Write(6, array, 4);
		SimpleBufferPool.Instance16.Free(array);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				JointWithoutSpaceLine @int = (JointWithoutSpaceLine)recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateType(@int))
				{
					Type = @int;
					key |= 1;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 2 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int2 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateWidth(int2))
				{
					MaxWidth = int2;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateLineIntensity(@double))
				{
					LineIntensity = @double;
					key |= 4;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 4 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int3 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateNumOfPasses(int3))
				{
					NumOfPasses = int3;
					key |= 8;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 5 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int4 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateWidth(int4))
				{
					LastPassWidth = int4;
					key |= 16;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 6 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				Orientation int5 = (Orientation)recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateOrientation(int5))
				{
					Orientation = int5;
					key |= 32;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		SimpleBufferPool.Instance16.Free(buffer);
		return result;
	}
}
