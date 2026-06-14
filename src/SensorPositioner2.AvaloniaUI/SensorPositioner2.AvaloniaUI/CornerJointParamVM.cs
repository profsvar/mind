using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class CornerJointParamVM : BaseVM, ICornerJointParamUI, INotifyPropertyChanged
{
	private int _segmentSize;

	private double _segmentThreshold;

	private double _angleTolerance;

	private double _nominalAngle;

	private double _leftBaseLineGap;

	private double _rightBaseLineGap;

	public int SegmentSize
	{
		get
		{
			return _segmentSize;
		}
		set
		{
			SetPropertyWithNotify(ref _segmentSize, value, "SegmentSize");
		}
	}

	public double SegmentThreshold
	{
		get
		{
			return _segmentThreshold;
		}
		set
		{
			SetPropertyWithNotify(ref _segmentThreshold, value, "SegmentThreshold");
		}
	}

	public double NominalAngle
	{
		get
		{
			return _nominalAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _nominalAngle, value, "NominalAngle");
		}
	}

	public double AngleTolerance
	{
		get
		{
			return _angleTolerance;
		}
		set
		{
			SetPropertyWithNotify(ref _angleTolerance, value, "AngleTolerance");
		}
	}

	public double LeftBaseLineGap
	{
		get
		{
			return _leftBaseLineGap;
		}
		set
		{
			SetPropertyWithNotify(ref _leftBaseLineGap, value, "LeftBaseLineGap");
		}
	}

	public double RightBaseLineGap
	{
		get
		{
			return _rightBaseLineGap;
		}
		set
		{
			SetPropertyWithNotify(ref _rightBaseLineGap, value, "RightBaseLineGap");
		}
	}

	public CornerJointParamVM()
	{
		_segmentSize = (int)IntegerMapping.Range1024Type2.Minimum;
		_segmentThreshold = DoubleMapping.Range10kType2.Convert(DoubleMapping.Range10kType2.Minimum);
	}
}
