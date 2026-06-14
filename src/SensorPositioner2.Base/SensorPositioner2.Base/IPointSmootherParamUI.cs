using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IPointSmootherParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	int SmoothFilterSize { get; set; }

	int MedianFilterHalfSize { get; set; }
}
