using System;

namespace SensorPositioner2.Core;

internal class LineEdgeLocatorParam : IRecordable, IRecordable<int>
{
	public const int MinGroupSizeKey = 1;

	public const int ThresholdKey = 2;

	public const int OutliersCountKey = 4;

	public int MinGroupSize;

	public double Threshold;

	public int OutliersCount;

	public int Refs { get; set; }

	public LineEdgeLocatorParam(int minGroupSize, double threshold, int outliersCount = 0)
	{
		if (!ValidateMinGroupSize(minGroupSize) || !ValidateThreshold(threshold) || !ValidateOutliersCount(outliersCount))
		{
			throw new ArgumentOutOfRangeException();
		}
		MinGroupSize = minGroupSize;
		Threshold = threshold;
		OutliersCount = outliersCount;
	}

	public LineEdgeLocatorParam(LineEdgeLocatorParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		MinGroupSize = otherInstance.MinGroupSize;
		Threshold = otherInstance.Threshold;
		OutliersCount = otherInstance.OutliersCount;
	}

	public bool CheckUpdateMinGroupSize(int val)
	{
		if (!ValidateMinGroupSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return MinGroupSize == val;
	}

	public bool CheckUpdateThreshold(double val)
	{
		if (!ValidateThreshold(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Threshold == val;
	}

	public bool CheckUpdateOutliersCount(int val)
	{
		if (!ValidateOutliersCount(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return OutliersCount == val;
	}

	private static bool ValidateMinGroupSize(int minGroupSize)
	{
		if (minGroupSize >= 1)
		{
			return minGroupSize <= 1024;
		}
		return false;
	}

	private static bool ValidateThreshold(double threshold)
	{
		if (threshold >= 0.01)
		{
			return threshold <= 10000.0;
		}
		return false;
	}

	private static bool ValidateOutliersCount(int outliersCount)
	{
		if (outliersCount >= 0)
		{
			return outliersCount <= 1024;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(MinGroupSize, array, 0);
		recordWriter.Write(1, array, 4);
		recordWriter.EndianConverter.Convert(Threshold, array, 0);
		recordWriter.Write(2, array, 8);
		recordWriter.EndianConverter.Convert(OutliersCount, array, 0);
		recordWriter.Write(3, array, 4);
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
				if (ValidateMinGroupSize(@int))
				{
					MinGroupSize = @int;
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
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateThreshold(@double))
				{
					Threshold = @double;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int2 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateOutliersCount(int2))
				{
					OutliersCount = int2;
					key |= 4;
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
