using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointWithoutSpaceUI : INotifyPropertyChanged
{
	void SetPosition(double val);
}
