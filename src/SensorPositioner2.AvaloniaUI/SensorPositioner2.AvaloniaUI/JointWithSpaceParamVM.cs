using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class JointWithSpaceParamVM : BaseVM, IJointWithSpaceParamUI, INotifyPropertyChanged
{
	private LocationType _locationType;

	private bool _fallbackHeightEnabled;

	private bool _localizedSearchEnabled;

	private int _segmentSize;

	private int _maxSegments;

	private int _minGroupSize;

	private int _numOfPointsToAverageOut;

	private double _segmentThreshold;

	private double _threshold;

	private double _minInterval;

	private double _localizedSearchRange;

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

	public int MaxSegments
	{
		get
		{
			return _maxSegments;
		}
		set
		{
			SetPropertyWithNotify(ref _maxSegments, value, "MaxSegments");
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

	public bool LocalizedSearchEnabled
	{
		get
		{
			return _localizedSearchEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _localizedSearchEnabled, value, "LocalizedSearchEnabled");
		}
	}

	public double LocalizedSearchRange
	{
		get
		{
			return _localizedSearchRange;
		}
		set
		{
			SetPropertyWithNotify(ref _localizedSearchRange, value, "LocalizedSearchRange");
		}
	}

	public JointWithSpaceParamVM()
	{
		_locationType = LocationType.Left;
		_segmentSize = (int)IntegerMapping.Range1024Type2.Minimum;
		_minGroupSize = (_numOfPointsToAverageOut = (int)IntegerMapping.Range1024Type1.Minimum);
		_maxSegments = (int)IntegerMapping.Range512.Minimum;
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_segmentThreshold = (_threshold = (_minInterval = (_localizedSearchRange = range10kType.Convert(range10kType.Minimum))));
	}
}
