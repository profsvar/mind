using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class JointWithoutSpaceParamVM : BaseVM, IJointWithoutSpaceParamUI, INotifyPropertyChanged
{
	private Orientation _lineOrientation;

	private int _maxLineWidth;

	private double _lineIntensity;

	private JointWithoutSpaceLine _lineType;

	private double _fitLineTolerance;

	private double _fitLinePercent;

	public Orientation LineOrientation
	{
		get
		{
			return _lineOrientation;
		}
		set
		{
			SetPropertyWithNotify(ref _lineOrientation, value, "LineOrientation");
		}
	}

	public int MaxLineWidth
	{
		get
		{
			return _maxLineWidth;
		}
		set
		{
			SetPropertyWithNotify(ref _maxLineWidth, value, "MaxLineWidth");
		}
	}

	public double LineIntensity
	{
		get
		{
			return _lineIntensity;
		}
		set
		{
			SetPropertyWithNotify(ref _lineIntensity, value, "LineIntensity");
		}
	}

	public JointWithoutSpaceLine LineType
	{
		get
		{
			return _lineType;
		}
		set
		{
			SetPropertyWithNotify(ref _lineType, value, "LineType");
		}
	}

	public double FitLineTolerance
	{
		get
		{
			return _fitLineTolerance;
		}
		set
		{
			SetPropertyWithNotify(ref _fitLineTolerance, value, "FitLineTolerance");
		}
	}

	public double FitLinePercent
	{
		get
		{
			return _fitLinePercent;
		}
		set
		{
			SetPropertyWithNotify(ref _fitLinePercent, value, "FitLinePercent");
		}
	}

	public JointWithoutSpaceParamVM()
	{
		_lineOrientation = Orientation.Vertical;
		_lineType = JointWithoutSpaceLine.White;
		_maxLineWidth = (int)IntegerMapping.Range1024Type3.Minimum;
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_fitLinePercent = range10kType.Convert(range10kType.Minimum);
	}
}
