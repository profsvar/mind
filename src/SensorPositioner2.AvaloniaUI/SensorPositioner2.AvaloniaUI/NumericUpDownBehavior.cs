using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SensorPositioner2.AvaloniaUI;

internal class NumericUpDownBehavior : AvaloniaObject
{
	public static readonly AttachedProperty<bool> DoValueSourceUpdatesProperty;

	public static bool GetDoValueSourceUpdates(AvaloniaObject element)
	{
		return element.GetValue(DoValueSourceUpdatesProperty);
	}

	public static void SetDoValueSourceUpdates(AvaloniaObject element, bool val)
	{
		element.SetValue(DoValueSourceUpdatesProperty, val);
	}

	static NumericUpDownBehavior()
	{
		DoValueSourceUpdatesProperty = AvaloniaProperty.RegisterAttached<NumericUpDownBehavior, NumericUpDown, bool>("DoValueSourceUpdates", defaultValue: false);
		DoValueSourceUpdatesProperty.Changed.AddClassHandler<NumericUpDown>(HandleDoValueSourceUpdates);
	}

	private static void HandleDoValueSourceUpdates(NumericUpDown source, AvaloniaPropertyChangedEventArgs args)
	{
		source.KeyDown -= OnKeyDown;
		source.LostFocus -= OnLostFocus;
		source.Spinned -= OnSpinned;
		object newValue = args.NewValue;
		bool flag = default(bool);
		int num;
		if (newValue is bool)
		{
			flag = (bool)newValue;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			source.KeyDown += OnKeyDown;
			source.LostFocus += OnLostFocus;
			source.Spinned += OnSpinned;
		}
	}

	private static void UpdateValueSource(object val)
	{
		if (val is AvaloniaObject target)
		{
			BindingOperations.GetBindingExpressionBase(target, NumericUpDown.ValueProperty)?.UpdateSource();
		}
	}

	private static void OnLostFocus(object sender, RoutedEventArgs e)
	{
		UpdateValueSource(sender);
	}

	private static void OnSpinned(object sender, SpinEventArgs e)
	{
		UpdateValueSource(sender);
	}

	private static void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			UpdateValueSource(sender);
		}
	}
}
