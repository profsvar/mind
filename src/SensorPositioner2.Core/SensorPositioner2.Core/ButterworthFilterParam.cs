using System;

namespace SensorPositioner2.Core;

internal class ButterworthFilterParam : IRecordable, IRecordable<int>
{
	public const int FilterSizeKey = 1;

	public int FilterSize;

	public int Refs { get; set; }

	public ButterworthFilterParam(int filterSize)
	{
		if (!ValidateFilterSize(filterSize))
		{
			throw new ArgumentOutOfRangeException();
		}
		FilterSize = filterSize;
	}

	public ButterworthFilterParam(ButterworthFilterParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		FilterSize = otherInstance.FilterSize;
	}

	public bool CheckUpdateFilterSize(int val)
	{
		if (!ValidateFilterSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return FilterSize == val;
	}

	public static bool ValidateFilterSize(int val)
	{
		if (val % 2 == 1 && val > 0)
		{
			return val < 1024;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(FilterSize, array, 0);
		recordWriter.Write(1, array, 4);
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
				int @int = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateFilterSize(@int))
				{
					FilterSize = @int;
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
