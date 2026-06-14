using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class LeftCornerParamVM : BaseVM, ILeftCornerParamUI, INotifyPropertyChanged
{
	private LocationType _locationType;

	private bool _fallbackHeightEnabled;

	private int _segmentSize;

	private int _minGroupSize;

	private int _numOfPointsToAverageOut;

	private double _segmentThreshold;

	private double _threshold;

	private double _minWidth;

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

	public int MinGroupSize
	{
		get
		{
			return _minGroupSize;
		}
		set
		{
			SetPropertyWithNotify(ref _minGroupSize, value, "MinGroupSize");
		}
	}

	public double Threshold
	{
		get
		{
			return _threshold;
		}
		set
		{
			SetPropertyWithNotify(ref _threshold, value, "Threshold");
		}
	}

	public double MinWidth
	{
		get
		{
			return _minWidth;
		}
		set
		{
			SetPropertyWithNotify(ref _minWidth, value, "MinWidth");
		}
	}

	public LocationType LocationType
	{
		get
		{
			return _locationType;
		}
		set
		{
			SetPropertyWithNotify(ref _locationType, value, "LocationType");
		}
	}

	public bool FallbackHeightEnabled
	{
		get
		{
			return _fallbackHeightEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _fallbackHeightEnabled, value, "FallbackHeightEnabled");
		}
	}

	public int NumOfPointsToAverageOut
	{
		get
		{
			return _numOfPointsToAverageOut;
		}
		set
		{
			SetPropertyWithNotify(ref _numOfPointsToAverageOut, value, "NumOfPointsToAverageOut");
		}
	}

	public LeftCornerParamVM()
	{
		_locationType = LocationType.Left;
		_segmentSize = (int)IntegerMapping.Range1024Type2.Minimum;
		_minGroupSize = (_numOfPointsToAverageOut = (int)IntegerMapping.Range1024Type1.Minimum);
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_segmentThreshold = (_threshold = (_minWidth = range10kType.Convert(range10kType.Minimum)));
	}
}
