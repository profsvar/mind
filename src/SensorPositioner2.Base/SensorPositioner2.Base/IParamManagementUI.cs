using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IParamManagementUI : INotifyPropertyChanged
{
	ICommand LoadCommand { get; set; }

	ICommand SaveCommand { get; set; }
}
