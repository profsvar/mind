using System.ComponentModel;
using Avalonia.Media;

namespace SensorPositioner2.AvaloniaUI;

public class MultiPassLevelItem : INotifyPropertyChanged
{
	private int _number;

	private IBrush _color;

	private double _width;

	private double _height;

	public int Number
	{
		get
		{
			return _number;
		}
		set
		{
			if (_number != value)
			{
				_number = value;
				NotifyPropertyChanged("Number");
			}
		}
	}

	public IBrush Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (_color != value)
			{
				_color = value;
				NotifyPropertyChanged("Color");
			}
		}
	}

	public double Width
	{
		get
		{
			return _width;
		}
		set
		{
			if (_width != value)
			{
				_width = value;
				NotifyPropertyChanged("Width");
			}
		}
	}

	public double Height
	{
		get
		{
			return _height;
		}
		set
		{
			if (_height != value)
			{
				_height = value;
				NotifyPropertyChanged("Height");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void NotifyPropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
