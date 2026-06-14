using System;

namespace SensorPositioner2.Core;

internal class ExposureParam : IRecordable, IRecordable<int>
{
	public const int ValueKey = 1;

	public const int IsEnabledKey = 2;

	public const int IsAutomaticKey = 4;

	public int Value;

	public bool IsEnabled;

	public bool IsAutomatic;

	public int Refs { get; set; }

	public ExposureParam(int value, bool isEnabled, bool isAutomatic)
	{
		if (!ValidateValue(value))
		{
			throw new ArgumentOutOfRangeException();
		}
		Value = value;
		IsEnabled = isEnabled;
		IsAutomatic = isAutomatic;
	}

	public ExposureParam(ExposureParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Value = otherInstance.Value;
		IsEnabled = otherInstance.IsEnabled;
		IsAutomatic = otherInstance.IsAutomatic;
	}

	public bool CheckUpdateIsEnabled(bool val)
	{
		return IsEnabled == val;
	}

	public bool CheckUpdateIsAutomatic(bool val)
	{
		return IsAutomatic == val;
	}

	public bool CheckUpdateValue(int val)
	{
		if (!ValidateValue(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Value == val;
	}

	public static bool ValidateValue(int val)
	{
		if (val >= 0)
		{
			return val <= 65000;
		}
		return false;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(Value, array, 0);
		recordWriter.Write(1, array, 4);
		checked
		{
			byte data = (byte)(IsEnabled ? 1 : 0);
			recordWriter.Write(2, data);
			data = (byte)(IsAutomatic ? 1 : 0);
			recordWriter.Write(3, data);
			SimpleBufferPool.Instance16.Free(array);
		}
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
				if (ValidateValue(@int))
				{
					Value = @int;
					key |= 1;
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
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3 && record.Length == 1)
			{
				byte b2 = recordReader.Read();
				if (b2 <= 1)
				{
					IsAutomatic = b2 == 1;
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
