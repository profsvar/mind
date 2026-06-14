using System;

namespace SensorPositioner2.Core;

internal class License
{
	public string Data { get; private set; }

	public string Signature { get; private set; }

	public License(string data, string signature)
	{
		if (data == null || signature == null)
		{
			throw new ArgumentNullException();
		}
		Data = data;
		Signature = signature;
	}
}
