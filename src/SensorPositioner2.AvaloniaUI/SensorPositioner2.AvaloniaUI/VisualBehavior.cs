using Avalonia;

namespace SensorPositioner2.AvaloniaUI;

internal class VisualBehavior : AvaloniaObject
{
	public static readonly AttachedProperty<int> InvalidateTriggerProperty;

	public static int GetInvalidateTrigger(AvaloniaObject element)
	{
		return element.GetValue(InvalidateTriggerProperty);
	}

	public static void SetInvalidateTrigger(AvaloniaObject element, int val)
	{
		element.SetValue(InvalidateTriggerProperty, val);
	}

	static VisualBehavior()
	{
		InvalidateTriggerProperty = AvaloniaProperty.RegisterAttached<VisualBehavior, Visual, int>("InvalidateTrigger", 0);
		InvalidateTriggerProperty.Changed.AddClassHandler<Visual>(HandleInvalidateTriggerChanged);
	}

	private static void HandleInvalidateTriggerChanged(Visual source, AvaloniaPropertyChangedEventArgs args)
	{
		source.InvalidateVisual();
	}
}
