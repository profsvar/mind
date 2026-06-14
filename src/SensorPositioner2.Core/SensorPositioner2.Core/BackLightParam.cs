using System;

namespace SensorPositioner2.Core;

internal class BackLightParam : IRecordable, IRecordable<int>
{
	public const int IsInternalEnabledKey = 1;

	public const int IsExternalEnabledKey = 2;

	public bool IsInternalEnabled;

	public bool IsExternalEnabled;

	public int Refs { get; set; }

	public BackLightParam(bool isInternalEnabled, bool isExternalEnabled)
	{
		IsInternalEnabled = isInternalEnabled;
		IsExternalEnabled = isExternalEnabled;
	}

	public BackLightParam(BackLightParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		IsInternalEnabled = otherInstance.IsInternalEnabled;
		IsExternalEnabled = otherInstance.IsExternalEnabled;
	}

	public bool CheckUpdateIsInternalEnabled(bool val)
	{
		return IsInternalEnabled == val;
	}

	public bool CheckUpdateIsExternalEnabled(bool val)
	{
		return IsExternalEnabled == val;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		checked
		{
			byte data = (byte)(IsInternalEnabled ? 1 : 0);
			recordWriter.Write(1, data);
			data = (byte)(IsExternalEnabled ? 1 : 0);
			recordWriter.Write(2, data);
		}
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
					IsInternalEnabled = b == 1;
					key |= 1;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 2 && record.Length == 1)
			{
				byte b2 = recordReader.Read();
				if (b2 <= 1)
				{
					IsExternalEnabled = b2 == 1;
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
		return result;
	}
}
