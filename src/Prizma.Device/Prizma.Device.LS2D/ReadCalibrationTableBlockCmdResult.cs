namespace Prizma.Device.LS2D;

public class ReadCalibrationTableBlockCmdResult : CommandResult
{
	public byte[] Data { get; }

	public int Offset { get; }

	public int Count { get; }

	internal ReadCalibrationTableBlockCmdResult(byte[] data, int offset, int count)
		: base(succeeded: true)
	{
		Data = data;
		Offset = offset;
		Count = count;
	}
}
