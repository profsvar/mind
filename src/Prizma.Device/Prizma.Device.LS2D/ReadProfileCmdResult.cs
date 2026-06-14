namespace Prizma.Device.LS2D;

public class ReadProfileCmdResult : CommandResult
{
	public LS2DProfile Profile { get; }

	internal ReadProfileCmdResult(LS2DProfile profile)
		: base(succeeded: true)
	{
		Profile = profile;
	}
}
