namespace Prizma.Device.LS2D;

internal sealed class DummyStateTracker : IStateUpdatable
{
	public static DummyStateTracker Instance = new DummyStateTracker();

	private DummyStateTracker()
	{
	}

	public void UpdateState(bool value)
	{
	}
}
