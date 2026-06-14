using System;

namespace SensorPositioner2.Core;

internal class IntParam : IRecordable, IRecordable<int>
{
	public const int ValueKey = 1;

	private readonly Func<int, bool> ValidateMethod;

	public int Value;

	public int Refs { get; set; }

	public IntParam(int value, Func<int, bool> validateMethod = null)
	{
		ValidateMethod = ((validateMethod == null) ? ((Func<int, bool>)((int v) => true)) : validateMethod);
		if (!ValidateMethod(value))
		{
			throw new ArgumentOutOfRangeException();
		}
		Value = value;
	}

	public IntParam(IntParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		ValidateMethod = otherInstance.ValidateMethod;
		Value = otherInstance.Value;
	}

	public bool CheckUpdateValue(int val)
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
				if (ValidateMethod(@int))
				{
					Value = @int;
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
