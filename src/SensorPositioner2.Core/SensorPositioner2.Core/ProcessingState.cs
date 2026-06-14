using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class ProcessingState : IRecordable, IRecordable<int>
{
	public struct MultiPassWeldingType1Data
	{
		public readonly int RowCount;

		public readonly int RowPosition;

		public MultiPassWeldingType1Data(int count, int position)
		{
			RowCount = count;
			RowPosition = position;
		}
	}

	private ProcessingStateFlags _flags;

	public ProfileType ProfileType { get; private set; }

	public TimeSpan LocalTimestamp { get; private set; }

	public double LocalPosAlongTheWeld { get; private set; }

	public Vertex2F? LastPoint { get; private set; }

	public MultiPassWeldingType1Data MultiPassWeldingType1data { get; private set; }

	public bool StrategyTypeChanged => _flags.HasFlag(ProcessingStateFlags.StrategyType);

	public bool ProfileTypeChanged => _flags.HasFlag(ProcessingStateFlags.ProfileType);

	public bool CoordinateSystemVersionChanged => _flags.HasFlag(ProcessingStateFlags.CoordinateSystemVersion);

	public bool UseExtPosAlongTheWeldChanged => _flags.HasFlag(ProcessingStateFlags.UseExtPosAlongTheWeld);

	public bool LinearRegressionEnabledChanged => _flags.HasFlag(ProcessingStateFlags.LinearRegressionEnabled);

	public bool PointSmoother1EnabledChanged => _flags.HasFlag(ProcessingStateFlags.PointSmoother1Enabled);

	public bool PointSmoother2EnabledChanged => _flags.HasFlag(ProcessingStateFlags.PointSmoother2Enabled);

	public bool RandomOutlierFilterEnabledChanged => _flags.HasFlag(ProcessingStateFlags.RandomOutlierFilterEnabled);

	public ProcessingState()
	{
	}

	public ProcessingState(ProfileType profileType, TimeSpan localTimestamp, double localPosAlongTheWeld, Vertex2F? lastPoint, MultiPassWeldingType1Data multiPassWeldingType1Data, ProcessingStateFlags flags)
	{
		ProfileType = profileType;
		LocalTimestamp = localTimestamp;
		LocalPosAlongTheWeld = localPosAlongTheWeld;
		LastPoint = lastPoint;
		MultiPassWeldingType1data = multiPassWeldingType1Data;
		_flags = flags;
	}

	public ProcessingState(ProcessingState otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		ProfileType = otherInstance.ProfileType;
		LocalTimestamp = otherInstance.LocalTimestamp;
		LocalPosAlongTheWeld = otherInstance.LocalPosAlongTheWeld;
		LastPoint = otherInstance.LastPoint;
		MultiPassWeldingType1data = otherInstance.MultiPassWeldingType1data;
		_flags = otherInstance._flags;
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance32.Get();
		recordWriter.EndianConverter.Convert((int)_flags, array, 0);
		recordWriter.Write(1, array, 4);
		recordWriter.EndianConverter.Convert((int)ProfileType, array, 0);
		recordWriter.Write(2, array, 4);
		recordWriter.EndianConverter.Convert(LocalTimestamp.Ticks, array, 0);
		recordWriter.Write(3, array, 8);
		recordWriter.EndianConverter.Convert(LocalPosAlongTheWeld, array, 0);
		recordWriter.Write(4, array, 8);
		array[0] = checked((byte)(LastPoint.HasValue ? 1 : 0));
		recordWriter.EndianConverter.Convert(LastPoint.GetValueOrDefault(), array, 1);
		recordWriter.Write(5, array, 17);
		recordWriter.EndianConverter.Convert(MultiPassWeldingType1data.RowCount, array, 0);
		recordWriter.EndianConverter.Convert(MultiPassWeldingType1data.RowPosition, array, 4);
		recordWriter.Write(6, array, 8);
		SimpleBufferPool.Instance32.Free(array);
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
				_flags = (ProcessingStateFlags)recordReader.EndianConverter.GetInt(buffer, 0);
			}
			else if (record.Index == 2 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				ProfileType = (ProfileType)recordReader.EndianConverter.GetInt(buffer, 0);
			}
			else if (record.Index == 3 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				long @long = recordReader.EndianConverter.GetLong(buffer, 0);
				LocalTimestamp = TimeSpan.FromTicks(@long);
			}
			else if (record.Index == 4 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				LocalPosAlongTheWeld = recordReader.EndianConverter.GetDouble(buffer, 0);
			}
			else if (record.Index == 5 && record.Length == 17)
			{
				byte b = recordReader.Read();
				recordReader.Read(16, buffer);
				LastPoint = ((b == 1) ? new Vertex2F?(recordReader.EndianConverter.GetVertex2F(buffer, 0)) : null);
				if (b > 1)
				{
					result = false;
				}
			}
			else if (record.Index == 6 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				int @int = recordReader.EndianConverter.GetInt(buffer, 0);
				int int2 = recordReader.EndianConverter.GetInt(buffer, 4);
				if (@int >= 1 && @int <= 12 && int2 >= 0 && int2 <= 12)
				{
					MultiPassWeldingType1data = new MultiPassWeldingType1Data(@int, int2);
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
