using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface ILinearRegressionParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	double WindowXSize { get; set; }

	double WindowYSize { get; set; }

	double MinValidPercent { get; set; }

	RegressionAxisType AxisType { get; set; }

	bool UseExternalCoordinates { get; set; }

	int AutoDisableDelay { get; set; }
}
