using Avalonia;
using Avalonia.Input;
using ScottPlot;
using ScottPlot.Interactivity;
using ScottPlot.Interactivity.UserActions;

namespace SensorPositioner2.AvaloniaUI;

internal static class CustomPlotExtensions
{
	public static Pixel ToPixel(this Point p)
	{
		return new Pixel(p.X, p.Y);
	}

	internal static void ProcessMouseDown(this UserInputProcessor processor, Pixel pixel, PointerUpdateKind kind)
	{
		processor.Process(kind switch
		{
			PointerUpdateKind.LeftButtonPressed => new LeftMouseDown(pixel), 
			PointerUpdateKind.MiddleButtonPressed => new MiddleMouseDown(pixel), 
			PointerUpdateKind.RightButtonPressed => new RightMouseDown(pixel), 
			_ => new Unknown("mouse down", kind.ToString()), 
		});
	}

	internal static void ProcessMouseUp(this UserInputProcessor processor, Pixel pixel, PointerUpdateKind kind)
	{
		processor.Process(kind switch
		{
			PointerUpdateKind.LeftButtonReleased => new LeftMouseUp(pixel), 
			PointerUpdateKind.MiddleButtonReleased => new MiddleMouseUp(pixel), 
			PointerUpdateKind.RightButtonReleased => new RightMouseUp(pixel), 
			_ => new Unknown("mouse up", kind.ToString()), 
		});
	}

	internal static void ProcessMouseMove(this UserInputProcessor processor, Pixel pixel)
	{
		processor.Process(new MouseMove(pixel));
	}

	internal static void ProcessMouseWheel(this UserInputProcessor processor, Pixel pixel, double delta)
	{
		IUserAction userAction2;
		if (!(delta > 0.0))
		{
			IUserAction userAction = new MouseWheelDown(pixel);
			userAction2 = userAction;
		}
		else
		{
			IUserAction userAction = new MouseWheelUp(pixel);
			userAction2 = userAction;
		}
		IUserAction userAction3 = userAction2;
		processor.Process(userAction3);
	}

	internal static void ProcessKeyDown(this UserInputProcessor processor, KeyEventArgs e)
	{
		IUserAction userAction = new KeyDown(GetKey(e.Key));
		processor.Process(userAction);
	}

	internal static void ProcessKeyUp(this UserInputProcessor processor, KeyEventArgs e)
	{
		IUserAction userAction = new KeyUp(GetKey(e.Key));
		processor.Process(userAction);
	}

	public static ScottPlot.Interactivity.Key GetKey(Avalonia.Input.Key avaKey)
	{
		return avaKey switch
		{
			Avalonia.Input.Key.LeftAlt => StandardKeys.Alt, 
			Avalonia.Input.Key.RightAlt => StandardKeys.Alt, 
			Avalonia.Input.Key.LeftShift => StandardKeys.Shift, 
			Avalonia.Input.Key.RightShift => StandardKeys.Shift, 
			Avalonia.Input.Key.LeftCtrl => StandardKeys.Control, 
			Avalonia.Input.Key.RightCtrl => StandardKeys.Control, 
			_ => new ScottPlot.Interactivity.Key(avaKey.ToString()), 
		};
	}
}
