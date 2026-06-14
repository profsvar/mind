using System;
using System.Security.Cryptography;

namespace Prizma.Base;

public sealed class PasswordHash
{
	public const int SaltBytes = 20;

	public const int HashBytes = 20;

	public const int DefaultHashIterations = 100000;

	private readonly int _hashIterations;

	private readonly byte[] _salt;

	private readonly byte[] _hash;

	public byte[] Salt => ArrayHelper.ArrayCopy(_salt);

	public byte[] Hash => ArrayHelper.ArrayCopy(_hash);

	public PasswordHash(byte[] salt, byte[] hash, int hashIterations = 100000)
	{
		if (salt == null || hash == null)
		{
			throw new ArgumentNullException();
		}
		if (salt.Length != 20 || hash.Length != 20 || hashIterations <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_hashIterations = hashIterations;
		_salt = ArrayHelper.ArrayCopy(salt);
		_hash = ArrayHelper.ArrayCopy(hash);
	}

	public static bool CalculatePasswordHash(string password, out PasswordHash passwordHash, int hashIterations = 100000)
	{
		if (hashIterations <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		passwordHash = null;
		if (password == null)
		{
			return false;
		}
		byte[] array = new byte[20];
		try
		{
			using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
			rNGCryptoServiceProvider.GetBytes(array);
		}
		catch (CryptographicException)
		{
			return false;
		}
		byte[] hash = CalcHash(password, array, hashIterations);
		passwordHash = new PasswordHash(array, hash, hashIterations);
		return true;
	}

	public bool Verify(string password)
	{
		if (password == null)
		{
			return false;
		}
		byte[] array = CalcHash(password, _salt, _hashIterations);
		for (int i = 0; i < 20; i = checked(i + 1))
		{
			if (_hash[i] != array[i])
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] CalcHash(string password, byte[] salt, int hashIterations)
	{
		using Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, salt, hashIterations);
		return rfc2898DeriveBytes.GetBytes(20);
	}
}
