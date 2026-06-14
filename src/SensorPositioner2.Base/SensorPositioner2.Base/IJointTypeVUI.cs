using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointTypeVUI : INotifyPropertyChanged
{
	double WeldingTorchGap { get; set; }

	void SetWeldableWidth(double val);
}
