using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class AvaloniaUIFactory : UIFactory
{
	private readonly WindowFactory _windowFactory;

	private readonly NotificationProvider _notificationProvider;

	private readonly PasswordVM _passwordVM;

	private readonly PasswordChangeVM _passwordChangeVM;

	private readonly string _styleName;

	private readonly int _clientId;

	private Window _mainWindow;

	private Window _passwordWindow;

	private Window _passwordChangeWindow;

	public TaskScheduler Context { get; }

	public IResultGraphicElementsFactory ResultGraphicElementsFactory { get; }

	public MainVM ViewModel { get; }

	public IMainView MainView => ViewModel;

	public ISettingsView SettingsView => ViewModel.Settings;

	public INotificationProvider NotificationProvider => _notificationProvider;

	public IPasswordView PasswordView
	{
		get
		{
			if (_passwordWindow == null)
			{
				_passwordWindow = _windowFactory.Create(WindowFactory.WindowType.Password, _passwordVM, _styleName);
			}
			return _passwordVM;
		}
	}

	public IPasswordChangeView PasswordChangeView
	{
		get
		{
			if (_passwordChangeWindow == null)
			{
				_passwordChangeWindow = _windowFactory.Create(WindowFactory.WindowType.PasswordChange, _passwordChangeVM, _styleName);
			}
			return _passwordChangeVM;
		}
	}

	public Window MainWindow
	{
		get
		{
			if (_mainWindow == null)
			{
				if (_styleName == "nanopi")
				{
					_mainWindow = _windowFactory.Create(WindowFactory.WindowType.NanoPi, ViewModel, _styleName);
				}
				else
				{
					_mainWindow = _windowFactory.Create(WindowFactory.WindowType.Main, ViewModel, _styleName);
				}
			}
			return _mainWindow;
		}
	}

	public AvaloniaUIFactory(string styleName, TaskScheduler context, int clientId = 0)
	{
		if (context == null)
		{
			throw new ArgumentNullException();
		}
		_windowFactory = new WindowFactory();
		_notificationProvider = new NotificationProvider(_windowFactory, styleName);
		_styleName = styleName;
		Context = context;
		ResultGraphicElementsFactory = new ResultGraphicElementsFactory();
		ViewModel = new MainVM(clientId);
		_passwordVM = new PasswordVM();
		_passwordChangeVM = new PasswordChangeVM();
		_clientId = clientId;
		ViewModel.ViewShown += VMViewShown;
	}

	private void VMViewShown(object sender, EventArgs e)
	{
		ViewModel.ViewShown -= VMViewShown;
		Task.Factory.StartNew(() => _notificationProvider.IsEnabled = true, CancellationToken.None, TaskCreationOptions.None, Context);
	}
}
