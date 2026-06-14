using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class VideoFrameRegionParam : IRecordable, IRecordable<int>
{
	public const int RegionKey = 1;

	public RectangleInt Region;

	public int Refs { get; set; }

	public VideoFrameRegionParam(RectangleInt region)
	{
		if (!ValidateRegion(region))
		{
			throw new ArgumentOutOfRangeException();
		}
		Region = region;
	}

	public VideoFrameRegionParam(VideoFrameRegionParam otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Region = otherInstance.Region;
	}

	public bool CheckUpdateRegion(RectangleInt val)
	{
		if (!ValidateRegion(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		return Region == val;
	}

	public static bool ValidateRegion(RectangleInt val)
	{
		checked
		{
			if (val.X >= 0 && (val.X & 0xF) == 0 && val.Width >= 16 && (val.Width & 7) == 0 && val.Y >= 0 && val.Height > 0 && val.X + val.Width <= 1280)
			{
				return val.Y + val.Height <= 1024;
			}
			return false;
		}
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(Region.X, array, 0);
		recordWriter.EndianConverter.Convert(Region.Y, array, 4);
		recordWriter.EndianConverter.Convert(Region.Width, array, 8);
		recordWriter.EndianConverter.Convert(Region.Height, array, 12);
		recordWriter.Write(1, array, 16);
		SimpleBufferPool.Instance16.Free(array);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				int @int = recordReader.EndianConverter.GetInt(buffer, 0);
				int int2 = recordReader.EndianConverter.GetInt(buffer, 4);
				int int3 = recordReader.EndianConverter.GetInt(buffer, 8);
				int int4 = recordReader.EndianConverter.GetInt(buffer, 12);
				RectangleInt rectangleInt = new RectangleInt(@int, int2, int3, int4);
				if (ValidateRegion(rectangleInt))
				{
					Region = rectangleInt;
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
