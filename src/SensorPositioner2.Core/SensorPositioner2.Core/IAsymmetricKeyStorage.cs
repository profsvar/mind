namespace SensorPositioner2.Core;

internal interface IAsymmetricKeyStorage
{
	string PublicPrivateKey { get; set; }

	string PublicKey { get; set; }
}
