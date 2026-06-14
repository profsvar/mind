namespace SensorPositioner2.Core;

internal interface ILicenseToBinaryConverter
{
	bool TryConvert(License license, out BinaryLicense binaryLicense);
}
