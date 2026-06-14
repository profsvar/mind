using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IMotorPCBParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	bool DriveVertically { get; set; }

	bool DriveHorizontally { get; set; }

	double XDriveThreshold { get; set; }

	double YDriveThreshold { get; set; }

	double DelayGap { get; set; }
}
