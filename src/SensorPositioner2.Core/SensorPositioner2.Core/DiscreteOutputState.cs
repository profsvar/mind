using Prizma.Base;

namespace SensorPositioner2.Core;

internal class DiscreteOutputState : IExternalSystemState, IRecordable, IRecordable<int>
{
	public static DiscreteOutputState Instance { get; } = new DiscreteOutputState();


	public ExternalSystemType Type => ExternalSystemType.DiscreteOutput;

	public Vertex2F WeldingTorchPosition => Vertex2F.Invalid;

	public double PositionAlongTheWeld => double.NaN;

	private DiscreteOutputState()
	{
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		return true;
	}

	public IExternalSystemState Clone()
	{
		return Instance;
	}
}
