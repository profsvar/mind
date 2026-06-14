using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ProfileSmootherParamVM : BaseVM, IProfileSmootherParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private int _filterSize;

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

	public ProfileSmootherParamVM()
	{
		_filterSize = (int)IntegerMapping.Range1023Type1.Minimum;
	}
}
