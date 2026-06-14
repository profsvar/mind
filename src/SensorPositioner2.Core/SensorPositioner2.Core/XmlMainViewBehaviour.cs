using System;
using System.Globalization;
using Prizma.Base;

namespace SensorPositioner2.Core;

public class XmlMainViewBehaviour
{
	private bool _setLocation;

	private Vertex _location = Vertex.Zero;

	private bool _setSize;

	private Vertex _size = new Vertex(1006, 749);

	private bool _allowResizing = true;

	private bool _allowUserClosing = true;

	private bool _showControlButtons = true;

	private bool _confirmClosing = true;

	public string SetLocation
	{
		get
		{
			return _setLocation.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_setLocation = result;
			}
		}
	}

	public string Location
	{
		get
		{
			return ToInvString(_location);
		}
		set
		{
			if (TryParse(value, out Vertex vertex))
			{
				_location = vertex;
			}
		}
	}

	public string SetSize
	{
		get
		{
			return _setSize.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_setSize = result;
			}
		}
	}

	public string Size
	{
		get
		{
			return ToInvString(_size);
		}
		set
		{
			if (TryParse(value, out Vertex vertex))
			{
				_size = vertex;
			}
		}
	}

	public string AllowResizing
	{
		get
		{
			return _allowResizing.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_allowResizing = result;
			}
		}
	}

	public string AllowUserClosing
	{
		get
		{
			return _allowUserClosing.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_allowUserClosing = result;
			}
		}
	}

	public string ShowControlButtons
	{
		get
		{
			return _showControlButtons.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_showControlButtons = result;
			}
		}
	}

	public string ConfirmClosing
	{
		get
		{
			return _confirmClosing.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_confirmClosing = result;
			}
		}
	}

	public XmlMainViewBehaviour()
	{
	}

	internal XmlMainViewBehaviour(MainViewBehaviour mainViewBehaviour)
	{
		_setLocation = mainViewBehaviour.SetLocation;
		_location = mainViewBehaviour.Location;
		_setSize = mainViewBehaviour.SetSize;
		_size = mainViewBehaviour.Size;
		_allowResizing = mainViewBehaviour.AllowResizing;
		_allowUserClosing = mainViewBehaviour.AllowUserClosing;
		_showControlButtons = mainViewBehaviour.ShowControlButtons;
		_confirmClosing = mainViewBehaviour.ConfirmClosing;
	}

	private static bool TryParse(string value, out Vertex vertex)
	{
		int num = value?.IndexOf("x", StringComparison.InvariantCultureIgnoreCase) ?? 0;
		if (num > 0 && TryParse(value.Substring(0, num), out int v) && TryParse(value.Substring(checked(num + 1)), out int v2))
		{
			vertex = new Vertex(v, v2);
			return true;
		}
		vertex = Vertex.Zero;
		return false;
	}

	private static bool TryParse(string value, out int v)
	{
		return int.TryParse(value, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out v);
	}

	private static string ToInvString(Vertex vertex)
	{
		return string.Format(NumberFormatInfo.InvariantInfo, "{0}x{1}", vertex.X, vertex.Y);
	}

	internal MainViewBehaviour ToMainViewBehaviour()
	{
		return new MainViewBehaviour(_setLocation, _location, _setSize, _size, _allowResizing, _allowUserClosing, _showControlButtons, _confirmClosing);
	}
}
