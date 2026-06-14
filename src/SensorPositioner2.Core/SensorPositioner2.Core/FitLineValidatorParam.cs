using System;

namespace SensorPositioner2.Core;

internal class FitLineValidatorParam : IRecordable, IRecordable<int>
{
	public const int ToleranceKey = 1;

	public const int PercentKey = 2;

	public double Tolerance;

	public double Percent;

	public int Refs { get; set; }

	public FitLineValidatorParam(double tolerance, double percent)
	{
		if (!ValidateTolerance(tolerance) || !ValidatePercent(percent))
		{
			throw new ArgumentOutOfRangeException();
		}
		Tolerance = tolerance;
		Percent = percent;
	}

	public FitLineValidatorParam(FitLineValidatorParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Tolerance = otherInstance.Tolerance;
		Percent = otherInstance.Percent;
	}

	public bool CheckUpdateTolerance(double val)
	{
		if (!ValidateTolerance(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Tolerance == val;
	}

	public bool CheckUpdatePercent(double val)
	{
		if (!ValidatePercent(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Percent == val;
	}

	private static bool ValidateTolerance(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	private static bool ValidatePercent(double val)
	{
		if (val >= 0.0)
		{
			return val <= 1.0;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(Tolerance, array, 0);
		recordWriter.Write(1, array, 8);
		recordWriter.EndianConverter.Convert(Percent, array, 0);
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
				if (ValidateTolerance(@double))
				{
					Tolerance = @double;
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
				if (ValidatePercent(double2))
				{
					Percent = double2;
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
