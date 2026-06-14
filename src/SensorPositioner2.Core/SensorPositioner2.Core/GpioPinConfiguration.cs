using System;

namespace SensorPositioner2.Core;

internal sealed class GpioPinConfiguration
{
	public int Chip { get; }

	public int Number { get; }

	public int Mode { get; }

	public bool OnValue { get; }

	public int DebounceDelay { get; }

	public GpioPinConfiguration(int chip, int number, int mode, bool onValue, int debounceDelay)
	{
		if (chip < 0 || number < 0 || !ValidateMode(mode) || debounceDelay < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		Chip = chip;
		Number = number;
		Mode = mode;
		OnValue = onValue;
		DebounceDelay = debounceDelay;
	}

	public static bool ValidateMode(int val)
	{
		if (val >= 0)
		{
			return val <= 3;
		}
		return false;
	}
}
