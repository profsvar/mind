using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IProfileRecordingParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }
}
