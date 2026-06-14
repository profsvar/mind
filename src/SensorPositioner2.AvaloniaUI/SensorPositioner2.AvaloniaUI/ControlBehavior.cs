using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace SensorPositioner2.AvaloniaUI;

internal class ControlBehavior : AvaloniaObject
{
	public static readonly AttachedProperty<ICommand> SizeChangedCommandProperty;

	public static ICommand GetSizeChangedCommand(AvaloniaObject element)
	{
		return element.GetValue(SizeChangedCommandProperty);
	}

	public static void SetSizeChangedCommand(AvaloniaObject element, ICommand val)
	{
		element.SetValue(SizeChangedCommandProperty, val);
	}

	static ControlBehavior()
	{
		SizeChangedCommandProperty = AvaloniaProperty.RegisterAttached<ControlBehavior, Control, ICommand>("SizeChangedCommand");
		SizeChangedCommandProperty.Changed.AddClassHandler<Control>(HandleSizeChangedCommandChanged);
	}

	private static void HandleSizeChangedCommandChanged(Control source, AvaloniaPropertyChangedEventArgs args)
	{
		source.SizeChanged -= SizeChangedHandler;
		if (args.NewValue is ICommand)
		{
			source.SizeChanged += SizeChangedHandler;
		}
	}

	private static void SizeChangedHandler(object source, SizeChangedEventArgs e)
	{
		if (source is Control control)
		{
			control.GetValue(SizeChangedCommandProperty)?.Execute(e.NewSize);
		}
	}
}
