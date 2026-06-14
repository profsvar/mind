using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class GeneralParamVM : BaseVM, IGeneralParamUI, INotifyPropertyChanged
{
	private bool _useExternalPositionAlongTheWeld;

	private bool _manageExposure;

	private bool _automaticExposure;

	private int _exposure;

	private double _speed;

	private double _heightStepLimit;

	private double _widthStepLimit;

	private double _weldingWireDiameter;

	public bool ManageExposure
	{
		get
		{
			return _manageExposure;
		}
		set
		{
			SetPropertyWithNotify(ref _manageExposure, value, "ManageExposure");
		}
	}

	public int Exposure
	{
		get
		{
			return _exposure;
		}
		set
		{
			SetPropertyWithNotify(ref _exposure, value, "Exposure");
		}
	}

	public bool AutomaticExposure
	{
		get
		{
			return _automaticExposure;
		}
		set
		{
			SetPropertyWithNotify(ref _automaticExposure, value, "AutomaticExposure");
		}
	}

	public bool UseExternalPositionAlongTheWeld
	{
		get
		{
			return _useExternalPositionAlongTheWeld;
		}
		set
		{
			SetPropertyWithNotify(ref _useExternalPositionAlongTheWeld, value, "UseExternalPositionAlongTheWeld");
		}
	}

	public double Speed
	{
		get
		{
			return _speed;
		}
		set
		{
			SetPropertyWithNotify(ref _speed, value, "Speed");
		}
	}

	public double HeightStepLimit
	{
		get
		{
			return _heightStepLimit;
		}
		set
		{
			SetPropertyWithNotify(ref _heightStepLimit, value, "HeightStepLimit");
		}
	}

	public double WidthStepLimit
	{
		get
		{
			return _widthStepLimit;
		}
		set
		{
			SetPropertyWithNotify(ref _widthStepLimit, value, "WidthStepLimit");
		}
	}

	public double WeldingWireDiameter
	{
		get
		{
			return _weldingWireDiameter;
		}
		set
		{
			SetPropertyWithNotify(ref _weldingWireDiameter, value, "WeldingWireDiameter");
		}
	}
}
