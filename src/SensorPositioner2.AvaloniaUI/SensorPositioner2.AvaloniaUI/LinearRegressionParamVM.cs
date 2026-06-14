using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class LinearRegressionParamVM : BaseVM, ILinearRegressionParamUI, INotifyPropertyChanged
{
	private RegressionAxisType _axisType;

	private bool _isEnabled;

	private bool _useExternalCoordinates;

	private double _windowXSize;

	private double _windowYSize;

	private double _minValidPercent;

	private int _autoDisableDelay;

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

	public double WindowXSize
	{
		get
		{
			return _windowXSize;
		}
		set
		{
			SetPropertyWithNotify(ref _windowXSize, value, "WindowXSize");
		}
	}

	public double WindowYSize
	{
		get
		{
			return _windowYSize;
		}
		set
		{
			SetPropertyWithNotify(ref _windowYSize, value, "WindowYSize");
		}
	}

	public double MinValidPercent
	{
		get
		{
			return _minValidPercent;
		}
		set
		{
			SetPropertyWithNotify(ref _minValidPercent, value, "MinValidPercent");
		}
	}

	public bool UseExternalCoordinates
	{
		get
		{
			return _useExternalCoordinates;
		}
		set
		{
			SetPropertyWithNotify(ref _useExternalCoordinates, value, "UseExternalCoordinates");
		}
	}

	public int AutoDisableDelay
	{
		get
		{
			return _autoDisableDelay;
		}
		set
		{
			SetPropertyWithNotify(ref _autoDisableDelay, value, "AutoDisableDelay");
		}
	}

	public RegressionAxisType AxisType
	{
		get
		{
			return _axisType;
		}
		set
		{
			if (SetPropertyWithNotify(ref _axisType, value, "AxisType"))
			{
				NotifyPropertyChanged("ConvertableAxisType");
			}
		}
	}

	public RegressionAxisType ConvertableAxisType
	{
		get
		{
			return _axisType;
		}
		set
		{
			if ((value & (RegressionAxisType)(-2147483648)) == 0)
			{
				AxisType |= value;
			}
			else
			{
				AxisType &= value;
			}
		}
	}

	public LinearRegressionParamVM()
	{
		DoubleMapping range1kType = DoubleMapping.Range1kType2;
		_windowXSize = (_windowYSize = range1kType.Convert(range1kType.Minimum));
	}
}
