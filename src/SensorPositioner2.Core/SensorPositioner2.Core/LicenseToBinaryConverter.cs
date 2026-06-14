using System;
using System.Text;

namespace SensorPositioner2.Core;

internal class LicenseToBinaryConverter : ILicenseToBinaryConverter
{
	private readonly Encoding _encoding;

	public LicenseToBinaryConverter(Encoding encoding)
	{
		if (encoding == null)
		{
			throw new ArgumentNullException();
		}
		_encoding = encoding;
	}

	public bool TryConvert(License license, out BinaryLicense binaryLicense)
	{
		binaryLicense = null;
		if (license == null)
		{
			return false;
		}
		try
		{
			byte[] bytes = _encoding.GetBytes(license.Data);
			byte[] signature = Convert.FromBase64String(license.Signature);
			binaryLicense = new BinaryLicense(bytes, signature);
			return true;
		}
		catch (EncoderFallbackException)
		{
		}
		catch (FormatException)
		{
		}
		return false;
	}
}
