using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class SettingsBuilder
{
	public MainViewBehaviour MainViewBehaviour { get; set; }

	public string PersistFile { get; set; }

	public string LicenseFile { get; set; }

	public string CalibrationFile { get; set; }

	public bool ReplayMode { get; set; }

	public string RecordingDir { get; set; }

	public ActionType ActiveActionTypes { get; set; }

	public SensorConfig SensorConfig { get; set; }

	public MotorPCBConfig MotorPCBConfig { get; set; }

	public ExternalCoordinateConfig ExternalCoordinateConfig { get; set; }

	public ExternalCoordinateConfig PhysicalCoordinateConfig { get; set; }

	public GpioConfig GpioConfig { get; set; }

	public int ServerPort { get; set; }

	public bool AutoStart { get; set; }

	public bool ShowDebugGraphics { get; set; }

	public int ProfileReadInterval { get; set; }

	public int InterpolationPointsCount { get; set; }

	public bool ReplaceModbusNaNTarget { get; set; }

	public MultiPassWeldingType MultiPassWeldingType { get; set; }

	public bool IsMultiPassWeldingInverted { get; set; }

	public bool SeparateModbusCoordinateLinking { get; set; }

	public ProfileType[] SupportedProfileTypes { get; set; }

	public ProfileType LastProfileType { get; set; }

	public int WeldingHistoryImageHeight { get; set; }

	public int ClientId { get; set; }

	public string Lang { get; set; }
}
