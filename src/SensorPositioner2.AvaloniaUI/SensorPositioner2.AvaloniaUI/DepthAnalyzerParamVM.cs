using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class DepthAnalyzerParamVM : BaseVM, IDepthAnalyzerParamUI, INotifyPropertyChanged
{
	private LocationType _locationType;

	private int _segmentSize;

	private int _minGroupSize;

	private double _segmentThreshold;

	private double _threshold;

	private double _leftSidewallAngle;

	private double _rightSidewallAngle;

	private double _sidewallThreshold;

	private double _sidewallAngleTolerance;

	private double _bottomSearchRadius;

	private double _sidewallDisregardZone;

	private double _weldingTorchGap;

	private double _leftEdgeGap;

	private double _rightEdgeGap;

	private double _centralZoneTolerance;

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

	public double LeftSidewallAngle
	{
		get
		{
			return _leftSidewallAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _leftSidewallAngle, value, "LeftSidewallAngle");
		}
	}

	public double RightSidewallAngle
	{
		get
		{
			return _rightSidewallAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _rightSidewallAngle, value, "RightSidewallAngle");
		}
	}

	public double SidewallThreshold
	{
		get
		{
			return _sidewallThreshold;
		}
		set
		{
			SetPropertyWithNotify(ref _sidewallThreshold, value, "SidewallThreshold");
		}
	}

	public double SidewallAngleTolerance
	{
		get
		{
			return _sidewallAngleTolerance;
		}
		set
		{
			SetPropertyWithNotify(ref _sidewallAngleTolerance, value, "SidewallAngleTolerance");
		}
	}

	public double BottomSearchRadius
	{
		get
		{
			return _bottomSearchRadius;
		}
		set
		{
			SetPropertyWithNotify(ref _bottomSearchRadius, value, "BottomSearchRadius");
		}
	}

	public double SidewallDisregardZone
	{
		get
		{
			return _sidewallDisregardZone;
		}
		set
		{
			SetPropertyWithNotify(ref _sidewallDisregardZone, value, "SidewallDisregardZone");
		}
	}

	public double WeldingTorchGap
	{
		get
		{
			return _weldingTorchGap;
		}
		set
		{
			SetPropertyWithNotify(ref _weldingTorchGap, value, "WeldingTorchGap");
		}
	}

	public double LeftEdgeGap
	{
		get
		{
			return _leftEdgeGap;
		}
		set
		{
			SetPropertyWithNotify(ref _leftEdgeGap, value, "LeftEdgeGap");
		}
	}

	public double RightEdgeGap
	{
		get
		{
			return _rightEdgeGap;
		}
		set
		{
			SetPropertyWithNotify(ref _rightEdgeGap, value, "RightEdgeGap");
		}
	}

	public double CentralZoneTolerance
	{
		get
		{
			return _centralZoneTolerance;
		}
		set
		{
			SetPropertyWithNotify(ref _centralZoneTolerance, value, "CentralZoneTolerance");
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

	public DepthAnalyzerParamVM()
	{
		_locationType = LocationType.Joint;
		_segmentSize = (int)IntegerMapping.Range1024Type2.Minimum;
		_minGroupSize = (int)IntegerMapping.Range1024Type1.Minimum;
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_segmentThreshold = (_threshold = (_bottomSearchRadius = (_sidewallThreshold = range10kType.Convert(range10kType.Minimum))));
	}
}
