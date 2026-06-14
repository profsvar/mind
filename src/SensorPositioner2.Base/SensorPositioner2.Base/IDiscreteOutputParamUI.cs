using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IDiscreteOutputParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	double WindowX { get; set; }

	double WindowY { get; set; }

	double AntiHysteresis { get; set; }
}
