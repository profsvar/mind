namespace SensorPositioner2.Core;

internal sealed class UnixTimerResolution : ISysTimerResolution
{
	public bool Set(int ms)
	{
		return true;
	}

	public void Restore()
	{
	}
}
