using System;

namespace SensorPositioner2.Core;

internal class StepLimitParam : IRecordable, IRecordable<int>
{
	public const int HeightLimitKey = 1;

	public const int WidthLimitKey = 2;

	public double HeightLimit;

	public double WidthLimit;

	public int Refs { get; set; }

	public StepLimitParam(double heightLimit, double widthLimit)
	{
		if (!ValidateLimit(heightLimit) || !ValidateLimit(widthLimit))
		{
			throw new ArgumentOutOfRangeException();
		}
		HeightLimit = heightLimit;
		WidthLimit = widthLimit;
	}

	public StepLimitParam(StepLimitParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		HeightLimit = otherInstance.HeightLimit;
		WidthLimit = otherInstance.WidthLimit;
	}

	public bool CheckUpdateHeightLimit(double val)
	{
		if (!ValidateLimit(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return HeightLimit == val;
	}

	public bool CheckUpdateWidthLimit(double val)
	{
		if (!ValidateLimit(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return WidthLimit == val;
	}

	private static bool ValidateLimit(double val)
	{
		if (val >= 0.0)
		{
			return val <= 1000.0;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(HeightLimit, array, 0);
		recordWriter.Write(1, array, 8);
		recordWriter.EndianConverter.Convert(WidthLimit, array, 0);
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
				if (ValidateLimit(@double))
				{
					HeightLimit = @double;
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
				if (ValidateLimit(double2))
				{
					WidthLimit = double2;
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
