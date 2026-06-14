using System.ComponentModel;
using System.Windows.Input;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class PasswordVM : BaseVM, IPasswordView, INotifyPropertyChanged
{
	private bool _isVisible;

	private bool _isCloseRequested;

	private string _passwordText;

	private ICommand _checkPasswordCommand;

	private ICommand _changePasswordCommand;

	public bool CanSetPassword => false;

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

	public string PasswordText
	{
		get
		{
			return _passwordText;
		}
		set
		{
			_passwordText = value;
			NotifyPropertyChanged("PasswordText");
		}
	}

	public bool IsCloseRequested
	{
		get
		{
			return _isCloseRequested;
		}
		set
		{
			SetPropertyWithNotify(ref _isCloseRequested, value, "IsCloseRequested");
		}
	}

	public ICommand CheckPasswordCommand
	{
		get
		{
			return _checkPasswordCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _checkPasswordCommand, value, "CheckPasswordCommand");
		}
	}

	public ICommand ChangePasswordCommand
	{
		get
		{
			return _changePasswordCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _changePasswordCommand, value, "ChangePasswordCommand");
		}
	}

	public void ClearText()
	{
		PasswordText = string.Empty;
	}

	public void ShowView()
	{
		IsVisible = true;
	}

	public void HideView()
	{
		IsVisible = false;
	}

	public void CloseView()
	{
		IsCloseRequested = true;
	}
}
