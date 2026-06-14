using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class RandomOutlierFilterParamVM : BaseVM, IRandomOutlierFilterParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private int _filterSize;

	private double _radius;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _isEnabled, value, "IsEnabled");
		}
	}

	public int FilterSize
	{
		get
		{
			return _filterSize;
		}
		set
		{
			SetPropertyWithNotify(ref _filterSize, value, "FilterSize");
		}
	}

	public double Radius
	{
		get
		{
			return _radius;
		}
		set
		{
			SetPropertyWithNotify(ref _radius, value, "Radius");
		}
	}

	public RandomOutlierFilterParamVM()
	{
		_filterSize = (int)IntegerMapping.Range1024Type1.Minimum;
		_radius = (double)DoubleMapping.Range10kType2.Minimum;
	}
}
