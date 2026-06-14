using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointWithoutSpaceParamUI : INotifyPropertyChanged
{
	JointWithoutSpaceLine LineType { get; set; }

	int MaxLineWidth { get; set; }

	double LineIntensity { get; set; }

	Orientation LineOrientation { get; set; }

	double FitLineTolerance { get; set; }

	double FitLinePercent { get; set; }
}
