namespace SensorPositioner2.Core;

internal struct Record
{
	public readonly int RecordOffset;

	public readonly int DataOffset;

	public readonly int Length;

	public readonly ushort Index;

	public readonly bool IsLeafRecord;

	public Record(ushort index, bool isLeafRecord, int recordOffset, int dataOffset, int length)
	{
		Index = index;
		IsLeafRecord = isLeafRecord;
		RecordOffset = recordOffset;
		DataOffset = dataOffset;
		Length = length;
	}
}
