using System;

namespace SensorPositioner2.Core;

internal class LicenseValidator
{
	private readonly IAsymmetricCrypt _crypt;

	private readonly ILicenseStorage _licenseStorage;

	private readonly ILicenseToBinaryConverter _licenseConverter;

	public LicenseValidator(IAsymmetricCrypt crypt, ILicenseStorage licenseStorage, ILicenseToBinaryConverter licenseConverter)
	{
		if (crypt == null || licenseStorage == null || licenseConverter == null)
		{
			throw new ArgumentNullException();
		}
		_crypt = crypt;
		_licenseStorage = licenseStorage;
		_licenseConverter = licenseConverter;
	}

	public virtual bool Validate(string data)
	{
		foreach (License license in _licenseStorage.GetLicenses())
		{
			if (license.Data == data && _licenseConverter.TryConvert(license, out var binaryLicense) && _crypt.TryValidateSignature(binaryLicense.Data, binaryLicense.Signature))
			{
				return true;
			}
		}
		return false;
	}
}
