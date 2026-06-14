using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface ICornerJointParamUI : INotifyPropertyChanged
{
	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	double NominalAngle { get; set; }

	double AngleTolerance { get; set; }

	double LeftBaseLineGap { get; set; }

	double RightBaseLineGap { get; set; }
}
