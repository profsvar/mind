using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media.Imaging;

namespace SensorPositioner2.AvaloniaUI;

public class MotionButton : TemplatedControl
{
	public static readonly DirectProperty<MotionButton, Bitmap> ImageSourceProperty;

	public static readonly DirectProperty<MotionButton, bool> IsPressedProperty;

	private Bitmap _imageSource;

	private bool _isPressed;

	public Bitmap ImageSource
	{
		get
		{
			return _imageSource;
		}
		set
		{
			SetAndRaise(ImageSourceProperty, ref _imageSource, value);
		}
	}

	public bool IsPressed
	{
		get
		{
			return _isPressed;
		}
		set
		{
			SetAndRaise(IsPressedProperty, ref _isPressed, value);
		}
	}

	static MotionButton()
	{
		ImageSourceProperty = AvaloniaProperty.RegisterDirect("ImageSource", (MotionButton o) => o.ImageSource, delegate(MotionButton o, Bitmap v)
		{
			o.ImageSource = v;
		});
		IsPressedProperty = AvaloniaProperty.RegisterDirect("IsPressed", (MotionButton o) => o.IsPressed, delegate(MotionButton o, bool v)
		{
			o.IsPressed = v;
		}, unsetValue: false, BindingMode.OneWayToSource);
	}
}
