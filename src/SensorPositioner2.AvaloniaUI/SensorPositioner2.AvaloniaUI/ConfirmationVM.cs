using System;

namespace SensorPositioner2.AvaloniaUI;

internal class ConfirmationVM : BaseVM
{
	public string Caption { get; }

	public string Text { get; }

	public ConfirmationVM(string caption, string text)
	{
		if (caption == null || text == null)
		{
			throw new ArgumentNullException();
		}
		Caption = caption;
		Text = text;
	}
}
