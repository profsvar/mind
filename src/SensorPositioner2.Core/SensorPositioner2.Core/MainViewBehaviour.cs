using Prizma.Base;

namespace SensorPositioner2.Core;

internal class MainViewBehaviour
{
	public readonly bool SetLocation;

	public readonly Vertex Location;

	public readonly bool SetSize;

	public readonly Vertex Size;

	public readonly bool AllowResizing;

	public readonly bool AllowUserClosing;

	public readonly bool ShowControlButtons;

	public readonly bool ConfirmClosing;

	public MainViewBehaviour(bool setLocation, Vertex location, bool setSize, Vertex size, bool allowResizing, bool allowUserClosing, bool showControlButtons, bool confirmClosing)
	{
		SetLocation = setLocation;
		Location = location;
		SetSize = setSize;
		Size = size;
		AllowResizing = allowResizing;
		AllowUserClosing = allowUserClosing;
		ShowControlButtons = showControlButtons;
		ConfirmClosing = confirmClosing;
	}
}
