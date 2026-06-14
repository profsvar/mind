using System;
using System.Collections.Generic;

namespace SensorPositioner2.Core;

internal sealed class GpioConfig
{
	public bool IsEnabled { get; }

	public Dictionary<int, GpioPinConfiguration> Configuration { get; }

	public GpioConfig(bool isEnabled, Dictionary<int, GpioPinConfiguration> configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException();
		}
		IsEnabled = isEnabled;
		Configuration = configuration;
	}
}
