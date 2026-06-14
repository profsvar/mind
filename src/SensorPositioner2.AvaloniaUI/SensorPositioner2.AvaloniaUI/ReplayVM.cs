using System.ComponentModel;
using System.Windows.Input;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ReplayVM : BaseVM, IReplayUI, INotifyPropertyChanged
{
	private bool _isVisible;

	private string _currentFile;

	private string _currentPosition;

	private string _totalPeriod;

	private ICommand _openFileCommand;

	private ICommand _playCommand;

	private ICommand _pauseCommand;

	private ICommand _forwardCommand;

	private ICommand _backwardCommand;

	private ICommand _stopCommand;

	private ICommand _exitCommand;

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

	public string CurrentFile
	{
		get
		{
			return _currentFile;
		}
		set
		{
			SetPropertyWithNotify(ref _currentFile, value, "CurrentFile");
		}
	}

	public string CurrentPosition
	{
		get
		{
			return _currentPosition;
		}
		set
		{
			SetPropertyWithNotify(ref _currentPosition, value, "CurrentPosition");
		}
	}

	public string TotalPeriod
	{
		get
		{
			return _totalPeriod;
		}
		set
		{
			SetPropertyWithNotify(ref _totalPeriod, value, "TotalPeriod");
		}
	}

	public ICommand OpenFileCommand
	{
		get
		{
			return _openFileCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _openFileCommand, value, "OpenFileCommand");
		}
	}

	public ICommand PlayCommand
	{
		get
		{
			return _playCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _playCommand, value, "PlayCommand");
		}
	}

	public ICommand PauseCommand
	{
		get
		{
			return _pauseCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _pauseCommand, value, "PauseCommand");
		}
	}

	public ICommand ForwardCommand
	{
		get
		{
			return _forwardCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _forwardCommand, value, "ForwardCommand");
		}
	}

	public ICommand BackwardCommand
	{
		get
		{
			return _backwardCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _backwardCommand, value, "BackwardCommand");
		}
	}

	public ICommand StopCommand
	{
		get
		{
			return _stopCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _stopCommand, value, "StopCommand");
		}
	}

	public ICommand ExitCommand
	{
		get
		{
			return _exitCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _exitCommand, value, "ExitCommand");
		}
	}

	public void SetCurrentFile(string val)
	{
		CurrentFile = val ?? string.Empty;
	}

	public void SetCurrentPosition(string val)
	{
		CurrentPosition = val;
	}

	public void SetTotalPeriod(string val)
	{
		TotalPeriod = val;
	}
}
