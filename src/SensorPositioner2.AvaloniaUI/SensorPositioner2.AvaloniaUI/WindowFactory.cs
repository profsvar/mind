using System;
using Avalonia.Controls;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class WindowFactory
{
	public enum WindowType
	{
		Main,
		NanoPi,
		Password,
		PasswordChange,
		Information,
		Confirmation
	}

	private readonly StyleStorage _styleStorage;

	public WindowFactory()
	{
		_styleStorage = new StyleStorage();
	}

	public Window Create(WindowType type, object dataContext, string styleName)
	{
		Window window = type switch
		{
			WindowType.Main => new MainWindow(), 
			WindowType.NanoPi => new NanoPiWindow(), 
			WindowType.Password => new PasswordWindow(), 
			WindowType.PasswordChange => new PasswordChangeWindow(), 
			WindowType.Information => new InformationWindow(), 
			WindowType.Confirmation => new ConfirmationWindow(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		window.DataContext = dataContext;
		ApplyStyle(window, styleName);
		QvazarWindowBranding.Apply(window);
		return window;
	}

	private void ApplyStyle(Window window, string styleName)
	{
		if (styleName != null && _styleStorage.TryGetStyle(styleName, out var style))
		{
			window.Styles.Add(style);
		}
	}
}
