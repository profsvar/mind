using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IRandomOutlierFilterParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	int FilterSize { get; set; }

	double Radius { get; set; }
}
