using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class ProfileResult : IRecordable, IRecordable<int>
{
	public Vertex2F DefaultPoint { get; set; }

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(DefaultPoint, array, 0);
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
				DefaultPoint = recordReader.EndianConverter.GetVertex2F(buffer, 0);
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
