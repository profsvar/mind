using System;

namespace SensorPositioner2.Core;

internal class LineEdgeSegmentSearcherParam : IRecordable, IRecordable<int>
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int MaxSegmentsKey = 4;

	public int SegmentSize;

	public double SegmentThreshold;

	public int MaxSegments;

	public int Refs { get; set; }

	public LineEdgeSegmentSearcherParam(int segmentSize, double segmentThreshold, int maxSegments)
	{
		if (!ValidateSegmentSize(segmentSize) || !ValidateSegmentThreshold(segmentThreshold) || !ValidateMaxSegments(maxSegments))
		{
			throw new ArgumentOutOfRangeException();
		}
		SegmentSize = segmentSize;
		SegmentThreshold = segmentThreshold;
		MaxSegments = maxSegments;
	}

	public LineEdgeSegmentSearcherParam(LineEdgeSegmentSearcherParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		SegmentSize = otherInstance.SegmentSize;
		SegmentThreshold = otherInstance.SegmentThreshold;
		MaxSegments = otherInstance.MaxSegments;
	}

	public bool CheckUpdateSegmentSize(int val)
	{
		if (!ValidateSegmentSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return SegmentSize == val;
	}

	public bool CheckUpdateSegmentThreshold(double val)
	{
		if (!ValidateSegmentThreshold(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return SegmentThreshold == val;
	}

	public bool CheckUpdateMaxSegments(int val)
	{
		if (!ValidateMaxSegments(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return MaxSegments == val;
	}

	private static bool ValidateSegmentSize(int val)
	{
		if (val >= 2)
		{
			return val <= 1024;
		}
		return false;
	}

	private static bool ValidateSegmentThreshold(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	private static bool ValidateMaxSegments(int val)
	{
		if (val >= 0)
		{
			return val <= 512;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(SegmentSize, array, 0);
		recordWriter.Write(1, array, 4);
		recordWriter.EndianConverter.Convert(SegmentThreshold, array, 0);
		recordWriter.Write(2, array, 8);
		recordWriter.EndianConverter.Convert(MaxSegments, array, 0);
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
				if (ValidateSegmentSize(@int))
				{
					SegmentSize = @int;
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
				if (ValidateSegmentThreshold(@double))
				{
					SegmentThreshold = @double;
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
				if (ValidateMaxSegments(int2))
				{
					MaxSegments = int2;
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
