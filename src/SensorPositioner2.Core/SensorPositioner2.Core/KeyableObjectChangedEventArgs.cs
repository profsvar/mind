namespace SensorPositioner2.Core;

internal struct KeyableObjectChangedEventArgs
{
	public int Key { get; }

	public KeyableObjectChangedEventArgs(int key)
	{
		Key = key;
	}
}
