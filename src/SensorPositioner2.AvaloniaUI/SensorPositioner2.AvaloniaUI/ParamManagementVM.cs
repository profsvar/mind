using System.ComponentModel;
using System.Windows.Input;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ParamManagementVM : BaseVM, IParamManagementUI, INotifyPropertyChanged
{
	private ICommand _loadCommand;

	private ICommand _saveCommand;

	public ICommand LoadCommand
	{
		get
		{
			return _loadCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _loadCommand, value, "LoadCommand");
		}
	}

	public ICommand SaveCommand
	{
		get
		{
			return _saveCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _saveCommand, value, "SaveCommand");
		}
	}
}
