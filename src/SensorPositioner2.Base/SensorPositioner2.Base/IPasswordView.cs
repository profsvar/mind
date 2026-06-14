using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IPasswordView : INotifyPropertyChanged
{
	string PasswordText { get; }

	ICommand CheckPasswordCommand { get; set; }

	ICommand ChangePasswordCommand { get; set; }

	void ClearText();

	void ShowView();

	void HideView();

	void CloseView();
}
