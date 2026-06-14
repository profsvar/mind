using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointWithSpaceUI : INotifyPropertyChanged
{
	int Sensitivity { get; set; }
}
