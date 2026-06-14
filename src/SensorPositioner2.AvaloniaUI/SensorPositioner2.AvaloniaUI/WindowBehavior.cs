using Avalonia;
using Avalonia.Controls;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class WindowBehavior : AvaloniaObject
{
	public static readonly AttachedProperty<bool> CloseTriggerProperty;

	public static readonly AttachedProperty<Vertex?> RequestedPositionProperty;

	public static bool GetCloseTrigger(AvaloniaObject element)
	{
		return element.GetValue(CloseTriggerProperty);
	}

	public static Vertex? GetRequestedPosition(AvaloniaObject element)
	{
		return element.GetValue(RequestedPositionProperty);
	}

	public static void SetCloseTrigger(AvaloniaObject element, bool val)
	{
		element.SetValue(CloseTriggerProperty, val);
	}

	public static void SetRequestedPosition(AvaloniaObject element, Vertex? val)
	{
		element.SetValue(RequestedPositionProperty, val);
	}

	static WindowBehavior()
	{
		CloseTriggerProperty = AvaloniaProperty.RegisterAttached<WindowBehavior, Window, bool>("CloseTrigger", defaultValue: false);
		RequestedPositionProperty = AvaloniaProperty.RegisterAttached<WindowBehavior, Window, Vertex?>("RequestedPosition");
		CloseTriggerProperty.Changed.AddClassHandler<Window>(HandleCloseTriggerChanged);
		RequestedPositionProperty.Changed.AddClassHandler<Window>(HandleRequestedPositionChanged);
	}

	private static void HandleCloseTriggerChanged(Window source, AvaloniaPropertyChangedEventArgs args)
	{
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
			source.Close();
		}
	}

	private static void HandleRequestedPositionChanged(Window source, AvaloniaPropertyChangedEventArgs args)
	{
		if (args.NewValue is Vertex vertex)
		{
			source.Position = new PixelPoint(vertex.X, vertex.Y);
		}
	}
}
