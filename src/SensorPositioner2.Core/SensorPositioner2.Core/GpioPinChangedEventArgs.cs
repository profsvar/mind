namespace SensorPositioner2.Core;

internal struct GpioPinChangedEventArgs
{
	public GpioPinConfiguration Pin { get; }

	public GpioPinChangedEventArgs(GpioPinConfiguration pin)
	{
		Pin = pin;
	}
}
