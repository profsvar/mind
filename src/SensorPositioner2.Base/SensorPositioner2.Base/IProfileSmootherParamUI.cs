using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IProfileSmootherParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	int FilterSize { get; set; }
}
