using System;

namespace SensorPositioner2.Core;

internal class DoubleParam : IRecordable, IRecordable<int>
{
	public const int ValueKey = 1;

	private readonly Func<double, bool> ValidateMethod;

	public double Value;

	public int Refs { get; set; }

	public DoubleParam(double value, Func<double, bool> validateMethod = null)
	{
		ValidateMethod = ((validateMethod == null) ? ((Func<double, bool>)((double v) => true)) : validateMethod);
		if (!ValidateMethod(value))
		{
			throw new ArgumentOutOfRangeException();
		}
		Value = value;
	}

	public DoubleParam(DoubleParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		ValidateMethod = otherInstance.ValidateMethod;
		Value = otherInstance.Value;
	}

	public bool CheckUpdateValue(double val)
	{
		if (!ValidateMethod(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Value == val;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(Value, array, 0);
		recordWriter.Write(1, array, 8);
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
				if (ValidateMethod(@double))
				{
					Value = @double;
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
