using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class CameraVM : BaseVM, ICameraUI, INotifyPropertyChanged
{
	private int _regionX;

	private int _regionY;

	private int _regionWidth;

	private int _regionHeight;

	public int RegionX
	{
		get
		{
			return _regionX;
		}
		set
		{
			if (SetPropertyWithNotify(ref _regionX, value, "RegionX"))
			{
				NotifyPropertyChanged("Region");
			}
		}
	}

	public int RegionY
	{
		get
		{
			return _regionY;
		}
		set
		{
			if (SetPropertyWithNotify(ref _regionY, value, "RegionY"))
			{
				NotifyPropertyChanged("Region");
			}
		}
	}

	public int RegionWidth
	{
		get
		{
			return _regionWidth;
		}
		set
		{
			if (SetPropertyWithNotify(ref _regionWidth, value, "RegionWidth"))
			{
				NotifyPropertyChanged("Region");
			}
		}
	}

	public int RegionHeight
	{
		get
		{
			return _regionHeight;
		}
		set
		{
			if (SetPropertyWithNotify(ref _regionHeight, value, "RegionHeight"))
			{
				NotifyPropertyChanged("Region");
			}
		}
	}

	public RectangleInt Region
	{
		get
		{
			return new RectangleInt(_regionX, _regionY, _regionWidth, _regionHeight);
		}
		set
		{
			RectangleInt region = Region;
			_regionX = value.X;
			_regionY = value.Y;
			_regionWidth = value.Width;
			_regionHeight = value.Height;
			if (RaiseIfChanged(region.X, _regionX, "RegionX") | RaiseIfChanged(region.Y, _regionY, "RegionY") | RaiseIfChanged(region.Width, _regionWidth, "RegionWidth") | RaiseIfChanged(region.Height, _regionHeight, "RegionHeight"))
			{
				NotifyPropertyChanged("Region");
			}
		}
	}

	private bool RaiseIfChanged(int oldVal, int val, string propertyName)
	{
		if (oldVal == val)
		{
			return false;
		}
		NotifyPropertyChanged(propertyName);
		return true;
	}

	public CameraVM()
	{
		_regionWidth = IntegerMapping.Range1280Type1.Convert(IntegerMapping.Range1280Type1.Maximum);
		_regionHeight = IntegerMapping.Range1024Type1.Convert(IntegerMapping.Range1024Type1.Maximum);
	}
}
