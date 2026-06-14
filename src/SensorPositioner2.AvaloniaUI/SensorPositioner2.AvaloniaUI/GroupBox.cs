using Avalonia;
using Avalonia.Controls;

namespace SensorPositioner2.AvaloniaUI;

public class GroupBox : ContentControl
{
	public static readonly DirectProperty<GroupBox, string> HeaderTextProperty;

	private string _headerText;

	public string HeaderText
	{
		get
		{
			return _headerText;
		}
		set
		{
			SetAndRaise(HeaderTextProperty, ref _headerText, value);
		}
	}

	static GroupBox()
	{
		HeaderTextProperty = AvaloniaProperty.RegisterDirect("HeaderText", (GroupBox o) => o.HeaderText, delegate(GroupBox o, string v)
		{
			o.HeaderText = v;
		});
	}
}
