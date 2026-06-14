namespace Prizma.Device.LS2D;

public class ReadSpecialBlockCmdResult : CommandResult
{
	public byte[] Data { get; }

	public int Offset { get; }

	public int Count { get; }

	public int BlockOffset { get; }

	internal ReadSpecialBlockCmdResult(byte[] data, int offset, int count, int blockOffset)
		: base(succeeded: true)
	{
		Data = data;
		Offset = offset;
		Count = count;
		BlockOffset = blockOffset;
	}
}
