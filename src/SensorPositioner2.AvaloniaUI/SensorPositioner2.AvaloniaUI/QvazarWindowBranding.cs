using System;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace SensorPositioner2.AvaloniaUI;

/// <summary>
/// Единый брендинг окон VIZIon: иконка, акцентные кнопки диалогов.
/// </summary>
internal static class QvazarWindowBranding
{
	private static readonly string IconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "vizion-icon.png");

	public static void Apply(Window window)
	{
		if (window == null)
		{
			return;
		}
		ApplyIcon(window);
		StyleDialogButtons(window);
	}

	private static void ApplyIcon(Window window)
	{
		if (!File.Exists(IconPath))
		{
			return;
		}
		try
		{
			window.Icon = new WindowIcon(IconPath);
		}
		catch
		{
			// embedded icon fallback остаётся из XAML
		}
	}

	private static void StyleDialogButtons(Window window)
	{
		if (window is not ConfirmationWindow)
		{
			return;
		}
		window.Opened += (_, _) =>
		{
			foreach (Button button in window.GetVisualDescendants().OfType<Button>())
			{
				if (button.IsDefault)
				{
					button.Classes.Add("accent");
				}
			}
		};
	}
}
