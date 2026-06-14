using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class InputElementBehavior : AvaloniaObject
{
	public static readonly AttachedProperty<ICommand> TappedCommandProperty;

	public static ICommand GetTappedCommand(AvaloniaObject element)
	{
		return element.GetValue(TappedCommandProperty);
	}

	public static void SetTappedCommand(AvaloniaObject element, ICommand val)
	{
		element.SetValue(TappedCommandProperty, val);
	}

	static InputElementBehavior()
	{
		TappedCommandProperty = AvaloniaProperty.RegisterAttached<InputElementBehavior, InputElement, ICommand>("TappedCommand");
		TappedCommandProperty.Changed.AddClassHandler<InputElement>(HandleTappedCommandChanged);
	}

	private static void HandleTappedCommandChanged(InputElement source, AvaloniaPropertyChangedEventArgs args)
	{
		source.Tapped -= TappedHandler;
		if (args.NewValue is ICommand)
		{
			source.Tapped += TappedHandler;
		}
	}

	private static void TappedHandler(object source, TappedEventArgs e)
	{
		if (source is InputElement inputElement && TryConvertPosition(e.GetPosition(inputElement), out var position))
		{
			inputElement.GetValue(TappedCommandProperty)?.Execute(position);
		}
	}

	private static bool TryConvertPosition(Point avaPosition, out Vertex position)
	{
		int intValue = 0;
		int intValue2 = 0;
		if (DoubleHelper.TryTruncateToInt32(Math.Round(avaPosition.X), ref intValue) && DoubleHelper.TryTruncateToInt32(Math.Round(avaPosition.Y), ref intValue2))
		{
			position = new Vertex(intValue, intValue2);
			return true;
		}
		position = default(Vertex);
		return false;
	}
}
