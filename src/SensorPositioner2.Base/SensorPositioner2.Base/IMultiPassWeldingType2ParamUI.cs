using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IMultiPassWeldingType2ParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	double Position { get; set; }
}
