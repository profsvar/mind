namespace Prizma.Device.LS2D;

public class ReadIdentificationCmdResult : CommandResult
{
	public Identification Identification { get; }

	internal byte[] RawData { get; }

	internal int DataOffset { get; }

	internal int DataCount { get; }

	internal ReadIdentificationCmdResult(Identification identification, byte[] rawData, int offset, int count)
		: base(succeeded: true)
	{
		Identification = identification;
		RawData = rawData;
		DataOffset = offset;
		DataCount = count;
	}

	internal bool TryParseSensorIdentification(out SensorIdentification result)
	{
		return SensorIdentification.TryParse(Identification, RawData, DataOffset, DataCount, out result);
	}
}
