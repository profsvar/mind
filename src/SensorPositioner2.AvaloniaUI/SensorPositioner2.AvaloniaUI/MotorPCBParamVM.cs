using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MotorPCBParamVM : BaseVM, IMotorPCBParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private bool _driveVertically;

	private bool _driveHorizontally;

	private double _xDriveThreshold;

	private double _yDriveThreshold;

	private double _delayGap;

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

	public bool DriveVertically
	{
		get
		{
			return _driveVertically;
		}
		set
		{
			SetPropertyWithNotify(ref _driveVertically, value, "DriveVertically");
		}
	}

	public bool DriveHorizontally
	{
		get
		{
			return _driveHorizontally;
		}
		set
		{
			SetPropertyWithNotify(ref _driveHorizontally, value, "DriveHorizontally");
		}
	}

	public double XDriveThreshold
	{
		get
		{
			return _xDriveThreshold;
		}
		set
		{
			SetPropertyWithNotify(ref _xDriveThreshold, value, "XDriveThreshold");
		}
	}

	public double YDriveThreshold
	{
		get
		{
			return _yDriveThreshold;
		}
		set
		{
			SetPropertyWithNotify(ref _yDriveThreshold, value, "YDriveThreshold");
		}
	}

	public double DelayGap
	{
		get
		{
			return _delayGap;
		}
		set
		{
			SetPropertyWithNotify(ref _delayGap, value, "DelayGap");
		}
	}

	public MotorPCBParamVM()
	{
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_xDriveThreshold = (_yDriveThreshold = range10kType.Convert(range10kType.Minimum));
	}
}
