namespace Prizma.Device.LS2D;

public class ReadSettingsCmdResult : CommandResult
{
	public Settings Settings { get; }

	internal byte[] RawData { get; }

	internal int DataOffset { get; }

	internal int DataCount { get; }

	internal ReadSettingsCmdResult(Settings settings, byte[] rawData, int offset, int count)
		: base(succeeded: true)
	{
		Settings = settings;
		RawData = rawData;
		DataOffset = offset;
		DataCount = count;
	}

	internal bool TryParseCameraSettings(out CameraSettings result)
	{
		return CameraSettings.TryParse(Settings, RawData, DataOffset, DataCount, out result);
	}

	internal bool TryParseSensorSettings(out SensorSettings result)
	{
		return SensorSettings.TryParse(Settings, RawData, DataOffset, DataCount, out result);
	}
}
