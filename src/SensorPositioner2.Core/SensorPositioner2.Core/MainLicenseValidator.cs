using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SensorPositioner2.Core.Properties;

namespace SensorPositioner2.Core;

internal class MainLicenseValidator
{
	private readonly LicenseValidator _validator;

	public MainLicenseValidator()
	{
		Encoding aSCII = Encoding.ASCII;
		MemoryKeyStorage memoryKeyStorage = new MemoryKeyStorage(null, Resources.RSAPublicKey);
		FileLicenseStorage licenseStorage = new FileLicenseStorage(Sys.Instance.LicenseFile, aSCII);
		LicenseToBinaryConverter licenseConverter = new LicenseToBinaryConverter(aSCII);
		try
		{
			RSACrypt crypt = new RSACrypt(memoryKeyStorage.PublicKey, "SHA512");
			_validator = new LicenseValidator(crypt, licenseStorage, licenseConverter);
		}
		catch (CryptographicException ex)
		{
			MessagesSP.Msg.TraceWarning(202, ex.Message);
		}
	}

	public bool Validate(string data)
	{
		if (_validator != null)
		{
			try
			{
				return _validator.Validate(data);
			}
			catch (ArgumentException)
			{
			}
			catch (IOException)
			{
			}
			catch (NotSupportedException)
			{
			}
		}
		return false;
	}
}
