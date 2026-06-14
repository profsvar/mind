using System.ComponentModel;
using System.Windows.Input;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ReplayModeVM : BaseVM, IReplayModeUI, INotifyPropertyChanged
{
	private bool _isVisible;

	private ICommand _startCommand;

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			SetPropertyWithNotify(ref _isVisible, value, "IsVisible");
		}
	}

	public ICommand StartCommand
	{
		get
		{
			return _startCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _startCommand, value, "StartCommand");
		}
	}
}
