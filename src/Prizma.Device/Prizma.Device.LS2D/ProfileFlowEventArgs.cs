namespace Prizma.Device.LS2D;

public struct ProfileFlowEventArgs
{
	public LS2DProfile Profile { get; }

	public ProfileFlowEventArgs(LS2DProfile profile)
	{
		Profile = profile;
	}
}
