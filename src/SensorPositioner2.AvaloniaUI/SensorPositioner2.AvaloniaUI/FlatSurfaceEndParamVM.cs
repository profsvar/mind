using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class FlatSurfaceEndParamVM : BaseVM, IFlatSurfaceEndParamUI, INotifyPropertyChanged
{
	private bool _isSurfaceAtTheLeft;

	private int _segmentSize;

	private int _minGroupSize;

	private int _outliersCount;

	private double _segmentThreshold;

	private double _threshold;

	public bool IsSurfaceAtTheLeft
	{
		get
		{
			return _isSurfaceAtTheLeft;
		}
		set
		{
			SetPropertyWithNotify(ref _isSurfaceAtTheLeft, value, "IsSurfaceAtTheLeft");
		}
	}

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

	public int OutliersCount
	{
		get
		{
			return _outliersCount;
		}
		set
		{
			SetPropertyWithNotify(ref _outliersCount, value, "OutliersCount");
		}
	}

	public FlatSurfaceEndParamVM()
	{
		_segmentSize = (int)IntegerMapping.Range1024Type2.Minimum;
		_minGroupSize = (int)IntegerMapping.Range1024Type1.Minimum;
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_segmentThreshold = (_threshold = range10kType.Convert(range10kType.Minimum));
	}
}
