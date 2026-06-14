using System;

namespace SensorPositioner2.AvaloniaUI;

internal class InformationVM : BaseVM
{
	public string Caption { get; }

	public string Text { get; }

	public InformationVM(string caption, string text)
	{
		if (caption == null || text == null)
		{
			throw new ArgumentNullException();
		}
		Caption = caption;
		Text = text;
	}
}
