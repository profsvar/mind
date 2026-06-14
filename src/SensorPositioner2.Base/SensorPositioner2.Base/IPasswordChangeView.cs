using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IPasswordChangeView : INotifyPropertyChanged
{
	ICommand SetPasswordCommand { get; set; }

	void ClearText();

	void ShowView();

	void HideView();

	void CloseView();
}
