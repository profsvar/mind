using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IWeldingHistoryParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	double HeightArea { get; set; }

	double DepthArea { get; set; }
}
