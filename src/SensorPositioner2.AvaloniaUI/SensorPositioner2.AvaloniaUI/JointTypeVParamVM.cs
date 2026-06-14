using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class JointTypeVParamVM : BaseVM, IJointTypeVParamUI, INotifyPropertyChanged
{
	private int _segmentSize;

	private int _minGroupSize;

	private double _segmentThreshold;

	private double _threshold;

	private double _weldingTorchGap;

	private double _leftEdgeGap;

	private double _rightEdgeGap;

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

	public JointTypeVParamVM()
	{
		_segmentSize = (int)IntegerMapping.Range1024Type2.Minimum;
		_minGroupSize = (int)IntegerMapping.Range1024Type1.Minimum;
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_segmentThreshold = (_threshold = range10kType.Convert(range10kType.Minimum));
	}
}
