using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LocationTypeParam : IRecordable, IRecordable<int>
{
	public const int LocationTypeKey = 1;

	private readonly Func<LocationType, bool> ValidateMethod;

	public LocationType LocationType;

	public int Refs { get; set; }

	public LocationTypeParam(LocationType locationType, Func<LocationType, bool> validateMethod = null)
	{
		ValidateMethod = ((validateMethod == null) ? ((Func<LocationType, bool>)((LocationType v) => Enum.IsDefined(typeof(LocationType), v))) : validateMethod);
		if (!ValidateMethod(locationType))
		{
			throw new ArgumentOutOfRangeException();
		}
		LocationType = locationType;
	}

	public LocationTypeParam(LocationTypeParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		ValidateMethod = otherInstance.ValidateMethod;
		LocationType = otherInstance.LocationType;
	}

	public bool CheckUpdateLocationType(LocationType val)
	{
		if (!ValidateMethod(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return LocationType == val;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert((int)LocationType, array, 0);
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
				LocationType @int = (LocationType)recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateMethod(@int))
				{
					LocationType = @int;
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
