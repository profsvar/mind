namespace Prizma.Device.LS2D;

public sealed class SensorSettings : CameraSettings
{
	public bool IsCalibrated { get; }

	internal SensorSettings(CameraSettings settings, bool isCalibrated)
		: base(settings)
	{
		IsCalibrated = isCalibrated;
	}

	internal static bool TryParse(Settings settings, byte[] rawData, int offset, int count, out SensorSettings result)
	{
		CameraSettings result2 = settings as CameraSettings;
		if (result2 == null && !CameraSettings.TryParse(settings, rawData, offset, count, out result2))
		{
			result = null;
			return false;
		}
		bool isCalibrated = rawData[checked(offset + 80)] == 0;
		result = new SensorSettings(result2, isCalibrated);
		return true;
	}
}
