using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class UniversalJointV1ParamVM : BaseVM, IUniversalJointV1ParamUI, INotifyPropertyChanged
{
	private int _lowFilterSize;

	private int _highFilterSize;

	private double _sensitivity;

	private double _chamferMaxSize;

	private double _minInterval;

	public int LowFilterSize
	{
		get
		{
			return _lowFilterSize;
		}
		set
		{
			SetPropertyWithNotify(ref _lowFilterSize, value, "LowFilterSize");
		}
	}

	public int HighFilterSize
	{
		get
		{
			return _highFilterSize;
		}
		set
		{
			SetPropertyWithNotify(ref _highFilterSize, value, "HighFilterSize");
		}
	}

	public double Sensitivity
	{
		get
		{
			return _sensitivity;
		}
		set
		{
			SetPropertyWithNotify(ref _sensitivity, value, "Sensitivity");
		}
	}

	public double ChamferMaxSize
	{
		get
		{
			return _chamferMaxSize;
		}
		set
		{
			SetPropertyWithNotify(ref _chamferMaxSize, value, "ChamferMaxSize");
		}
	}

	public double MinInterval
	{
		get
		{
			return _minInterval;
		}
		set
		{
			SetPropertyWithNotify(ref _minInterval, value, "MinInterval");
		}
	}

	public UniversalJointV1ParamVM()
	{
		_lowFilterSize = (_highFilterSize = (int)IntegerMapping.Range1023Type1.Minimum);
		_sensitivity = DoubleMapping.Range10Type1.Convert(DoubleMapping.Range10Type1.Minimum);
	}
}
