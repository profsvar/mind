using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class Settings
{
	public MainViewBehaviour MainViewBehaviour { get; }

	public string PersistFile { get; }

	public string LicenseFile { get; }

	public string CalibrationFile { get; }

	public bool ReplayMode { get; }

	public string RecordingDir { get; }

	public ActionType ActiveActionTypes { get; }

	public SensorConfig SensorConfig { get; }

	public MotorPCBConfig MotorPCBConfig { get; }

	public ExternalCoordinateConfig ExternalCoordinateConfig { get; }

	public ExternalCoordinateConfig PhysicalCoordinateConfig { get; }

	public GpioConfig GpioConfig { get; }

	public int ServerPort { get; }

	public bool AutoStart { get; }

	public bool ShowDebugGraphics { get; set; }

	public int ProfileReadInterval { get; }

	public int InterpolationPointsCount { get; }

	public bool ReplaceModbusNaNTarget { get; }

	public MultiPassWeldingType MultiPassWeldingType { get; }

	public bool IsMultiPassWeldingInverted { get; }

	public bool SeparateModbusCoordinateLinking { get; }

	public ProfileType[] SupportedProfileTypes { get; }

	public ProfileType LastProfileType { get; set; }

	public int WeldingHistoryImageHeight { get; set; }

	public int ClientId { get; }

	public string Lang { get; }

	public Settings(SettingsBuilder builder)
	{
		if (builder == null)
		{
			throw new ArgumentNullException();
		}
		MainViewBehaviour = builder.MainViewBehaviour;
		PersistFile = builder.PersistFile;
		LicenseFile = builder.LicenseFile;
		CalibrationFile = builder.CalibrationFile;
		ReplayMode = builder.ReplayMode;
		RecordingDir = builder.RecordingDir;
		ActiveActionTypes = builder.ActiveActionTypes;
		SensorConfig = builder.SensorConfig;
		MotorPCBConfig = builder.MotorPCBConfig;
		ExternalCoordinateConfig = builder.ExternalCoordinateConfig;
		PhysicalCoordinateConfig = builder.PhysicalCoordinateConfig;
		GpioConfig = builder.GpioConfig;
		ServerPort = builder.ServerPort;
		AutoStart = builder.AutoStart;
		ShowDebugGraphics = builder.ShowDebugGraphics;
		ProfileReadInterval = builder.ProfileReadInterval;
		InterpolationPointsCount = builder.InterpolationPointsCount;
		ReplaceModbusNaNTarget = builder.ReplaceModbusNaNTarget;
		MultiPassWeldingType = builder.MultiPassWeldingType;
		IsMultiPassWeldingInverted = builder.IsMultiPassWeldingInverted;
		SeparateModbusCoordinateLinking = builder.SeparateModbusCoordinateLinking;
		SupportedProfileTypes = builder.SupportedProfileTypes;
		LastProfileType = builder.LastProfileType;
		WeldingHistoryImageHeight = builder.WeldingHistoryImageHeight;
		ClientId = builder.ClientId;
		Lang = builder.Lang;
	}
}
