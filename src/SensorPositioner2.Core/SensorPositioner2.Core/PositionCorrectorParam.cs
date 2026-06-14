using System;

namespace SensorPositioner2.Core;

internal class PositionCorrectorParam : IRecordable, IRecordable<int>
{
	public const int Gap1Key = 1;

	public const int Gap2Key = 2;

	public double Gap1;

	public double Gap2;

	public int Refs { get; set; }

	public PositionCorrectorParam(double gap1, double gap2)
	{
		if (!ValidateGap(gap1) || !ValidateGap(gap2))
		{
			throw new ArgumentOutOfRangeException();
		}
		Gap1 = gap1;
		Gap2 = gap2;
	}

	public PositionCorrectorParam(PositionCorrectorParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Gap1 = otherInstance.Gap1;
		Gap2 = otherInstance.Gap2;
	}

	public bool CheckUpdateGap1(double val)
	{
		if (!ValidateGap(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Gap1 == val;
	}

	public bool CheckUpdateGap2(double val)
	{
		if (!ValidateGap(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Gap2 == val;
	}

	private static bool ValidateGap(double val)
	{
		if (val >= 0.0)
		{
			return val <= 10000.0;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(Gap1, array, 0);
		recordWriter.Write(1, array, 8);
		recordWriter.EndianConverter.Convert(Gap2, array, 0);
		recordWriter.Write(2, array, 8);
		SimpleBufferPool.Instance16.Free(array);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateGap(@double))
				{
					Gap1 = @double;
					key |= 1;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 2 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double2 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateGap(double2))
				{
					Gap2 = double2;
					key |= 2;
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
