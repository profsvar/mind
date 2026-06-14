using System;
using System.Security.Cryptography;

namespace SensorPositioner2.Core;

internal class RSACrypt : IAsymmetricCrypt
{
	private readonly RSACryptoServiceProvider _provider;

	private readonly object _hashAlgorithm;

	public RSACrypt(string publicKey, object hashAlgorithm)
	{
		if (hashAlgorithm == null)
		{
			throw new ArgumentNullException();
		}
		_hashAlgorithm = hashAlgorithm;
		_provider = new RSACryptoServiceProvider();
		_provider.FromXmlString(publicKey);
	}

	public bool TryValidateSignature(byte[] data, byte[] sign)
	{
		try
		{
			return _provider.VerifyData(data, _hashAlgorithm, sign);
		}
		catch (ArgumentException)
		{
		}
		catch (CryptographicException)
		{
		}
		return false;
	}
}
