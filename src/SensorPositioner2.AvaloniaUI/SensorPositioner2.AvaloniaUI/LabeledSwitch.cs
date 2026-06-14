using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace SensorPositioner2.AvaloniaUI;

public class LabeledSwitch : TemplatedControl
{
	public static readonly DirectProperty<LabeledSwitch, bool> ValueProperty;

	public static readonly DirectProperty<LabeledSwitch, string> TextProperty;

	private bool _value;

	private string _text;

	public bool Value
	{
		get
		{
			return _value;
		}
		set
		{
			SetAndRaise(ValueProperty, ref _value, value);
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

	static LabeledSwitch()
	{
		ValueProperty = AvaloniaProperty.RegisterDirect("Value", (LabeledSwitch o) => o.Value, delegate(LabeledSwitch o, bool v)
		{
			o.Value = v;
		}, unsetValue: false, BindingMode.TwoWay);
		TextProperty = AvaloniaProperty.RegisterDirect("Text", (LabeledSwitch o) => o.Text, delegate(LabeledSwitch o, string v)
		{
			o.Text = v;
		});
	}
}
