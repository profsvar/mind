using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class DiscreteOutputParamVM : BaseVM, IDiscreteOutputParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private double _windowX;

	private double _windowY;

	private double _antiHysteresis;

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

	public double WindowX
	{
		get
		{
			return _windowX;
		}
		set
		{
			SetPropertyWithNotify(ref _windowX, value, "WindowX");
		}
	}

	public double WindowY
	{
		get
		{
			return _windowY;
		}
		set
		{
			SetPropertyWithNotify(ref _windowY, value, "WindowY");
		}
	}

	public double AntiHysteresis
	{
		get
		{
			return _antiHysteresis;
		}
		set
		{
			SetPropertyWithNotify(ref _antiHysteresis, value, "AntiHysteresis");
		}
	}

	public DiscreteOutputParamVM()
	{
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_windowX = (_windowY = range10kType.Convert(range10kType.Minimum));
	}
}
