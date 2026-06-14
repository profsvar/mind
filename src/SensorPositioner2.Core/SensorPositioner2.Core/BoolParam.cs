using System;

namespace SensorPositioner2.Core;

internal class BoolParam : IRecordable, IRecordable<int>
{
	public const int ValueKey = 1;

	public bool Value;

	public int Refs { get; set; }

	public BoolParam(bool value)
	{
		Value = value;
	}

	public BoolParam(BoolParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Value = otherInstance.Value;
	}

	public bool CheckUpdateValue(bool val)
	{
		return Value == val;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte data = checked((byte)(Value ? 1 : 0));
		recordWriter.Write(1, data);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 1)
			{
				byte b = recordReader.Read();
				if (b <= 1)
				{
					Value = b == 1;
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
		return result;
	}
}
