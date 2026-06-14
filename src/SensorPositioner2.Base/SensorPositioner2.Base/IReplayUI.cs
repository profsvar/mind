using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IReplayUI : INotifyPropertyChanged
{
	ICommand OpenFileCommand { get; set; }

	ICommand PlayCommand { get; set; }

	ICommand PauseCommand { get; set; }

	ICommand ForwardCommand { get; set; }

	ICommand BackwardCommand { get; set; }

	ICommand StopCommand { get; set; }

	ICommand ExitCommand { get; set; }

	void SetCurrentFile(string val);

	void SetCurrentPosition(string val);

	void SetTotalPeriod(string val);
}
