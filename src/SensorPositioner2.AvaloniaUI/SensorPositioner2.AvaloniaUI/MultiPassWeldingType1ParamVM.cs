using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MultiPassWeldingType1ParamVM : BaseVM, IMultiPassWeldingType1ParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private int _rowCount;

	private int _rowPosition;

	private double _step;

	private int _rootPassages;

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

	public int RowCount
	{
		get
		{
			return _rowCount;
		}
		set
		{
			SetPropertyWithNotify(ref _rowCount, value, "RowCount");
		}
	}

	public int RowPosition
	{
		get
		{
			return _rowPosition;
		}
		set
		{
			SetPropertyWithNotify(ref _rowPosition, value, "RowPosition");
		}
	}

	public double Step
	{
		get
		{
			return _step;
		}
		set
		{
			SetPropertyWithNotify(ref _step, value, "Step");
		}
	}

	public int RootPassages
	{
		get
		{
			return _rootPassages;
		}
		set
		{
			SetPropertyWithNotify(ref _rootPassages, value, "RootPassages");
		}
	}

	public MultiPassWeldingType1ParamVM()
	{
		_rowCount = (int)IntegerMapping.Range12Type1.Minimum;
		_step = DoubleMapping.Range1kType1.Convert(DoubleMapping.Range1kType1.Minimum);
	}
}
