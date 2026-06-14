using System;

namespace SensorPositioner2.Core;

internal class BinaryLicense
{
	public byte[] Data { get; private set; }

	public byte[] Signature { get; private set; }

	public BinaryLicense(byte[] data, byte[] signature)
	{
		if (data == null || signature == null)
		{
			throw new ArgumentNullException();
		}
		Data = data;
		Signature = signature;
	}
}
