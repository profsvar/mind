using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class NotificationProvider : INotificationProvider
{
	private readonly WindowFactory _windowFactory;

	private readonly List<string> _delayedErrors;

	private readonly string _styleName;

	private bool _isEnabled;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
			if (!_isEnabled)
			{
				return;
			}
			foreach (string delayedError in _delayedErrors)
			{
				ShowError(delayedError);
			}
			_delayedErrors.Clear();
		}
	}

	public NotificationProvider(WindowFactory windowFactory, string styleName)
	{
		_windowFactory = windowFactory ?? throw new ArgumentNullException();
		_styleName = styleName;
		_delayedErrors = new List<string>();
	}

	private Window GetMainWindow()
	{
		return (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
	}

	public Task<bool?> ShowConfirmation(string msg)
	{
		Window mainWindow = GetMainWindow();
		if (mainWindow == null)
		{
			return Task.FromResult<bool?>(null);
		}
		ConfirmationVM dataContext = new ConfirmationVM(AvaloniaMessages.Instance.Msg.ConfirmationCaption, msg);
		Window window = _windowFactory.Create(WindowFactory.WindowType.Confirmation, dataContext, _styleName);
		try
		{
			return window.ShowDialog<bool?>(mainWindow);
		}
		catch (InvalidOperationException exception)
		{
			return Task.FromException<bool?>(exception);
		}
	}

	public Task ShowError(string errorMsg)
	{
		Window mainWindow = GetMainWindow();
		if (mainWindow == null)
		{
			return Task.CompletedTask;
		}
		InformationVM dataContext = new InformationVM(AvaloniaMessages.Instance.Msg.ErrorCaption, errorMsg);
		Window window = _windowFactory.Create(WindowFactory.WindowType.Information, dataContext, _styleName);
		try
		{
			return window.ShowDialog(mainWindow);
		}
		catch (InvalidOperationException exception)
		{
			if (!IsEnabled)
			{
				_delayedErrors.Add(errorMsg);
			}
			return Task.FromException(exception);
		}
	}
}
