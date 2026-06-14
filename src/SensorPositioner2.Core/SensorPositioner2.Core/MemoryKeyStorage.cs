namespace SensorPositioner2.Core;

internal class MemoryKeyStorage : IAsymmetricKeyStorage
{
	public string PublicPrivateKey { get; set; }

	public string PublicKey { get; set; }

	public MemoryKeyStorage()
	{
	}

	public MemoryKeyStorage(string publicPrivateKey, string publicKey)
	{
		PublicPrivateKey = publicPrivateKey;
		PublicKey = publicKey;
	}
}
