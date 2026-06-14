using System;

namespace SensorPositioner2.Core;

internal class FallbackHeightLocatorParam : IRecordable, IRecordable<int>
{
	public const int IsEnabledKey = 1;

	public const int NumOfPointsToAverageOutKey = 2;

	public bool IsEnabled;

	public int NumOfPointsToAverageOut;

	public int Refs { get; set; }

	public FallbackHeightLocatorParam(bool isEnabled, int numOfPointsToAverageOut)
	{
		if (!ValidateNumOfPointsToAverageOut(numOfPointsToAverageOut))
		{
			throw new ArgumentOutOfRangeException();
		}
		IsEnabled = isEnabled;
		NumOfPointsToAverageOut = numOfPointsToAverageOut;
	}

	public FallbackHeightLocatorParam(FallbackHeightLocatorParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		IsEnabled = otherInstance.IsEnabled;
		NumOfPointsToAverageOut = otherInstance.NumOfPointsToAverageOut;
	}

	public bool CheckUpdateIsEnabled(bool val)
	{
		return IsEnabled == val;
	}

	public bool CheckUpdateNumOfPointsToAverageOut(int val)
	{
		if (!ValidateNumOfPointsToAverageOut(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return NumOfPointsToAverageOut == val;
	}

	private static bool ValidateNumOfPointsToAverageOut(int numOfPointsToAverageOut)
	{
		if (numOfPointsToAverageOut >= 1)
		{
			return numOfPointsToAverageOut <= 1024;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		byte data = checked((byte)(IsEnabled ? 1 : 0));
		recordWriter.Write(1, data);
		recordWriter.EndianConverter.Convert(NumOfPointsToAverageOut, array, 0);
		recordWriter.Write(2, array, 4);
		SimpleBufferPool.Instance16.Free(array);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 1)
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
			else if (record.Index == 2 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int @int = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateNumOfPointsToAverageOut(@int))
				{
					NumOfPointsToAverageOut = @int;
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
