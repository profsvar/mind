namespace Prizma.Device.LS2D;

public class LearnTimeVarianceCmdResult : CommandResult
{
	public int TimeVariance { get; }

	internal LearnTimeVarianceCmdResult(int timeVariance)
		: base(succeeded: true)
	{
		TimeVariance = timeVariance;
	}
}
