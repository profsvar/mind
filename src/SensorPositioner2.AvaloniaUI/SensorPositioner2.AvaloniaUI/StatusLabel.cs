using Avalonia;
using Avalonia.Controls.Primitives;

namespace SensorPositioner2.AvaloniaUI;

public class StatusLabel : TemplatedControl
{
	public static readonly DirectProperty<StatusLabel, StatusLabelColor> StatusValueProperty;

	public static readonly DirectProperty<StatusLabel, string> TextProperty;

	private StatusLabelColor _statusValue;

	private string _text;

	public StatusLabelColor StatusValue
	{
		get
		{
			return _statusValue;
		}
		set
		{
			SetAndRaise(StatusValueProperty, ref _statusValue, value);
		}
	}

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			SetAndRaise(TextProperty, ref _text, value);
		}
	}

	static StatusLabel()
	{
		StatusValueProperty = AvaloniaProperty.RegisterDirect("StatusValue", (StatusLabel o) => o.StatusValue, delegate(StatusLabel o, StatusLabelColor v)
		{
			o.StatusValue = v;
		}, StatusLabelColor.Gray);
		TextProperty = AvaloniaProperty.RegisterDirect("Text", (StatusLabel o) => o.Text, delegate(StatusLabel o, string v)
		{
			o.Text = v;
		});
	}
}
