using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class PointSmootherParamVM : BaseVM, IPointSmootherParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private int _smoothFilterSize;

	private int _medianFilterHalfSize;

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

	public int SmoothFilterSize
	{
		get
		{
			return _smoothFilterSize;
		}
		set
		{
			SetPropertyWithNotify(ref _smoothFilterSize, value, "SmoothFilterSize");
		}
	}

	public int MedianFilterHalfSize
	{
		get
		{
			return _medianFilterHalfSize;
		}
		set
		{
			SetPropertyWithNotify(ref _medianFilterHalfSize, value, "MedianFilterHalfSize");
		}
	}

	public PointSmootherParamVM()
	{
		_smoothFilterSize = (int)IntegerMapping.Range1024Type1.Minimum;
	}
}
