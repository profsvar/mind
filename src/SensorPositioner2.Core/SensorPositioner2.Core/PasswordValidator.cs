using System;
using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class PasswordValidator
{
	private const int HashIterations = 100000;

	private readonly string _passwordFilePath;

	private PasswordHash _hash;

	public bool HasPasswordHash { get; private set; }

	public PasswordValidator(string passwordFilePath)
	{
		_passwordFilePath = passwordFilePath ?? throw new ArgumentNullException();
	}

	public void Initialize()
	{
		ReadFile();
	}

	private void ReadFile()
	{
		try
		{
			HasPasswordHash = false;
			_hash = null;
			if (!File.Exists(_passwordFilePath))
			{
				return;
			}
			HasPasswordHash = true;
			using FileStream input = new FileStream(_passwordFilePath, FileMode.Open, FileAccess.Read);
			using BinaryReader binaryReader = new BinaryReader(input);
			byte[] array = binaryReader.ReadBytes(20);
			byte[] array2 = binaryReader.ReadBytes(20);
			if (array.Length == 20 && array2.Length == 20)
			{
				_hash = new PasswordHash(array, array2);
			}
		}
		catch
		{
		}
	}

	private bool WriteHash(PasswordHash val)
	{
		try
		{
			using FileStream fileStream = new FileStream(_passwordFilePath, FileMode.Open, FileAccess.Write);
			fileStream.Write(val.Salt, 0, 20);
			fileStream.Write(val.Hash, 0, 20);
		}
		catch
		{
			return false;
		}
		return true;
	}

	public bool CheckPassword(string val)
	{
		return _hash?.Verify(val) ?? false;
	}

	public bool SetPassword(string val)
	{
		if (!PasswordHash.CalculatePasswordHash(val, out var passwordHash))
		{
			return false;
		}
		bool num = WriteHash(passwordHash);
		if (num)
		{
			HasPasswordHash = true;
			_hash = passwordHash;
			return num;
		}
		Initialize();
		return num;
	}
}
