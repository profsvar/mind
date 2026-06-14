namespace SensorPositioner2.Core;

internal interface IAsymmetricCrypt
{
	bool TryValidateSignature(byte[] data, byte[] sign);
}
