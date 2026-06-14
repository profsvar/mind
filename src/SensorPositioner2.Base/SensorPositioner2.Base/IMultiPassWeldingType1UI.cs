using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IMultiPassWeldingType1UI : INotifyPropertyChanged
{
	MultiPassWeldingMode Mode { get; set; }

	double Step { get; set; }

	int ManualRowCount { get; set; }

	int CurrentManualPosition { get; set; }

	ICommand IncAutoRowCountCommand { get; set; }

	ICommand DecAutoRowCountCommand { get; set; }

	void SetAutoState(IMultiPassWeldingAutoState val);

	void SetIsRowCountChangable(bool val);

	void SetMaxManualPosition(int val);
}
