using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IWidthFilterParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	double MinY { get; set; }

	double MaxY { get; set; }
}
