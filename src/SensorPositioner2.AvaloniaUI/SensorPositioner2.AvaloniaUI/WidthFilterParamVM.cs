using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class WidthFilterParamVM : BaseVM, IWidthFilterParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private double _minY;

	private double _maxY;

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

	public double MinY
	{
		get
		{
			return _minY;
		}
		set
		{
			SetPropertyWithNotify(ref _minY, value, "MinY");
		}
	}

	public double MaxY
	{
		get
		{
			return _maxY;
		}
		set
		{
			SetPropertyWithNotify(ref _maxY, value, "MaxY");
		}
	}
}
