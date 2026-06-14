using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class SensorVM : BaseVM, ISensorUI, INotifyPropertyChanged
{
	private bool _isVisible;

	private bool _isReading;

	private bool _laserState;

	private StatusLabelColor _sensorState;

	private bool _showTemp;

	private bool _isHighTemp;

	private string _temp;

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			SetPropertyWithNotify(ref _isVisible, value, "IsVisible");
		}
	}

	public bool IsReading
	{
		get
		{
			return _isReading;
		}
		set
		{
			SetPropertyWithNotify(ref _isReading, value, "IsReading");
		}
	}

	public bool LaserState
	{
		get
		{
			return _laserState;
		}
		set
		{
			SetPropertyWithNotify(ref _laserState, value, "LaserState");
		}
	}

	public StatusLabelColor SensorState
	{
		get
		{
			return _sensorState;
		}
		set
		{
			SetPropertyWithNotify(ref _sensorState, value, "SensorState");
		}
	}

	public string Temp
	{
		get
		{
			return _temp;
		}
		set
		{
			SetPropertyWithNotify(ref _temp, value, "Temp");
		}
	}

	public bool ShowTemp
	{
		get
		{
			return _showTemp;
		}
		set
		{
			SetPropertyWithNotify(ref _showTemp, value, "ShowTemp");
		}
	}

	public bool IsHighTemp
	{
		get
		{
			return _isHighTemp;
		}
		set
		{
			SetPropertyWithNotify(ref _isHighTemp, value, "IsHighTemp");
		}
	}

	public void SetIsHighTemp(bool val)
	{
		IsHighTemp = val;
	}

	public void SetShowTemp(bool val)
	{
		ShowTemp = val;
	}

	public void SetState(bool val)
	{
		SensorState = ((!val) ? StatusLabelColor.Red : StatusLabelColor.Green);
	}

	public void SetTemp(string val)
	{
		Temp = val;
	}
}
