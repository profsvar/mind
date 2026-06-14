using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SensorPositioner2.AvaloniaUI;

internal class ToggleStyledRadioButton : RadioButton
{
	protected override Type StyleKeyOverride => typeof(ToggleButton);
}
