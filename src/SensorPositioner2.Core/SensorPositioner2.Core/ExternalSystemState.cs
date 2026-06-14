using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class ExternalSystemState : IExternalSystemState, IRecordable, IRecordable<int>
{
	public abstract ExternalSystemType Type { get; }

	public virtual Vertex2F WeldingTorchPosition { get; protected set; }

	public virtual double PositionAlongTheWeld { get; protected set; }

	public ExternalSystemState()
	{
	}

	public ExternalSystemState(Vertex2F weldingTorchPosition, double positionAlongTheWeld)
	{
		WeldingTorchPosition = weldingTorchPosition;
		PositionAlongTheWeld = positionAlongTheWeld;
	}

	public ExternalSystemState(ExternalSystemState otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		WeldingTorchPosition = otherInstance.WeldingTorchPosition;
		PositionAlongTheWeld = otherInstance.PositionAlongTheWeld;
	}

	public abstract IExternalSystemState Clone();

	public virtual void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance32.Get();
		recordWriter.EndianConverter.Convert(WeldingTorchPosition, array, 0);
		recordWriter.Write(1, array, 16);
		recordWriter.EndianConverter.Convert(PositionAlongTheWeld, array, 0);
		recordWriter.Write(2, array, 8);
		SimpleBufferPool.Instance32.Free(array);
	}

	public virtual bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance32.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				WeldingTorchPosition = recordReader.EndianConverter.GetVertex2F(buffer, 0);
			}
			else if (record.Index == 2 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				PositionAlongTheWeld = recordReader.EndianConverter.GetDouble(buffer, 0);
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		SimpleBufferPool.Instance32.Free(buffer);
		return result;
	}
}
