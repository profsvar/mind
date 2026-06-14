using System;

namespace SensorPositioner2.Core;

internal class LocalizedSearchParam : IRecordable, IRecordable<int>
{
	public const int IsEnabledKey = 1;

	public const int RangeKey = 2;

	public double Range;

	public bool IsEnabled;

	public int Refs { get; set; }

	public LocalizedSearchParam(bool isEnabled, double range)
	{
		if (!ValidateRange(range))
		{
			throw new ArgumentOutOfRangeException();
		}
		IsEnabled = isEnabled;
		Range = range;
	}

	public LocalizedSearchParam(LocalizedSearchParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		IsEnabled = otherInstance.IsEnabled;
		Range = otherInstance.Range;
	}

	public bool CheckUpdateIsEnabled(bool val)
	{
		return IsEnabled == val;
	}

	public bool CheckUpdateRange(double val)
	{
		if (!ValidateRange(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Range == val;
	}

	private static bool ValidateRange(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(Range, array, 0);
		recordWriter.Write(1, array, 8);
		byte data = checked((byte)(IsEnabled ? 1 : 0));
		recordWriter.Write(2, data);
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
				if (ValidateRange(@double))
				{
					Range = @double;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 2 && record.Length == 1)
			{
				byte b = recordReader.Read();
				if (b <= 1)
				{
					IsEnabled = b == 1;
					key |= 1;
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
