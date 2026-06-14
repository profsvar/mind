using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Dialogs;
using Avalonia.Logging;

namespace SensorPositioner2.AvaloniaUI;

internal static class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		BuildAvaloniaApp().StartWithClassicDesktopLifetime(args, ShutdownMode.OnMainWindowClose);
	}

	public static AppBuilder BuildAvaloniaApp()
	{
		AppBuilder builder = AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont();
		if (Environment.OSVersion.Platform == PlatformID.Unix)
		{
			builder = builder.UseManagedSystemDialogs();
		}
		return builder.LogToTrace(LogEventLevel.Warning);
	}
}
