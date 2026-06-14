using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface ITargetPosition : INotifyPropertyChanged
{
	double ManualTargetX { get; set; }

	double ManualTargetY { get; set; }

	ICommand TargetXByCurrentCommand { get; set; }

	ICommand TargetYByCurrentCommand { get; set; }

	ICommand TargetByCurrentCommand { get; set; }

	ICommand ClearTargetCommand { get; set; }

	ICommand ClearTargetXCommand { get; set; }

	ICommand ClearTargetYCommand { get; set; }

	ICommand CorrectTargetXCommand { get; set; }

	ICommand CorrectTargetYCommand { get; set; }

	void SetSeparateCoordinateLinking(bool val);

	void SetCurrentTargetX(double val);

	void SetCurrentTargetY(double val);
}
