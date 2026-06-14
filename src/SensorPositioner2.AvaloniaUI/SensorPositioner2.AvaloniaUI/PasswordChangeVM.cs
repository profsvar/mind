using System.ComponentModel;
using System.Windows.Input;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class PasswordChangeVM : BaseVM, IPasswordChangeView, INotifyPropertyChanged
{
	private bool _isVisible;

	private bool _isCloseRequested;

	private string _passwordText;

	private ICommand _setPasswordCommand;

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

	public ICommand SetPasswordCommand
	{
		get
		{
			return _setPasswordCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _setPasswordCommand, value, "SetPasswordCommand");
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
