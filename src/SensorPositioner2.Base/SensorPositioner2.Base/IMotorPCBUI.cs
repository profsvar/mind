using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IMotorPCBUI : INotifyPropertyChanged
{
	ITargetPosition TargetPosition { get; }

	bool AutoMode { get; set; }

	MotorPCBHorizontalDrive ManualHDrive { get; }

	MotorPCBVerticalDrive ManualVDrive { get; }

	void SetStatus(bool val);

	void SetDriveStatus(MotorPCBDriveState val);

	void SetIsAutoModeEnabled(bool val);

	void SetIsManualMoveControlsEnabled(bool val);
}
