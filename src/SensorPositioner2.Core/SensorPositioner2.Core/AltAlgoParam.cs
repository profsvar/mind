using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class AltAlgoParam : IRecordable, IRecordable<int>
{
	public const int ProfileTypeKey = 1;

	public const int HasPriorityKey = 2;

	public ProfileType? ProfileType;

	public bool HasPriority;

	public int Refs { get; set; }

	public AltAlgoParam(ProfileType? profileType, bool hasPriority)
	{
		ProfileType = profileType;
		HasPriority = hasPriority;
	}

	public AltAlgoParam(AltAlgoParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		ProfileType = otherInstance.ProfileType;
		HasPriority = otherInstance.HasPriority;
	}

	public bool CheckUpdateProfileType(ProfileType? val)
	{
		return ProfileType == val;
	}

	public bool CheckUpdateHasPriority(bool val)
	{
		return HasPriority == val;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		int v = (int)(ProfileType.HasValue ? ProfileType.Value : ((ProfileType)(-1)));
		recordWriter.EndianConverter.Convert(v, array, 0);
		recordWriter.Write(1, array, 4);
		byte data = checked((byte)(HasPriority ? 1 : 0));
		recordWriter.Write(2, data);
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
				ProfileType = (Enum.IsDefined(typeof(ProfileType), @int) ? new ProfileType?((ProfileType)@int) : null);
				key |= 1;
			}
			else if (record.Index == 2 && record.Length == 1)
			{
				byte b = recordReader.Read();
				if (b <= 1)
				{
					HasPriority = b == 1;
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
