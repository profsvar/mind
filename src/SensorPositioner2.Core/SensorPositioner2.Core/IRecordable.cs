namespace SensorPositioner2.Core;

internal interface IRecordable<T>
{
	void WriteToStream(RecordWriter recordWriter);

	bool TryReadFromStream(RecordReader recordReader, int bytes, out T key);
}
internal interface IRecordable : IRecordable<int>
{
}
