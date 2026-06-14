using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IReplayModeUI : INotifyPropertyChanged
{
	ICommand StartCommand { get; set; }
}
