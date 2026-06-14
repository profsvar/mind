namespace SensorPositioner2.Core;

internal interface ISysTimerResolution
{
	bool Set(int ms);

	void Restore();
}
