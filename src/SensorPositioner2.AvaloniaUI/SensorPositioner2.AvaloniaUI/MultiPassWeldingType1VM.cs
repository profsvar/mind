using System.ComponentModel;
using System.Windows.Input;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MultiPassWeldingType1VM : BaseVM, IMultiPassWeldingType1UI, INotifyPropertyChanged
{
	private bool _autoMode;

	private MultiPassWeldingMode _mode;

	private IMultiPassWeldingLayout _weldingLayout;

	private string _currentLevel;

	private string _startLevelWidth;

	private string _actualStep;

	private int _autoRowCount;

	private int _autoPosition;

	private double _step;

	private bool _isAutoRowCountChangable;

	private bool _isAutoModeAwaiting;

	private int _manualRowCount;

	private int _manualPosition;

	private ICommand _incAutoRowCountCommand;

	private ICommand _decAutoRowCountCommand;

	public bool AutoMode
	{
		get
		{
			return _autoMode;
		}
		set
		{
			SetPropertyWithNotify(ref _autoMode, value, "AutoMode");
		}
	}

	public MultiPassWeldingMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			SetPropertyWithNotify(ref _mode, value, "Mode");
			AutoMode = _mode == MultiPassWeldingMode.Auto;
		}
	}

	public string CurrentLevel
	{
		get
		{
			return _currentLevel;
		}
		set
		{
			SetPropertyWithNotify(ref _currentLevel, value, "CurrentLevel");
		}
	}

	public string StartLevelWidth
	{
		get
		{
			return _startLevelWidth;
		}
		set
		{
			SetPropertyWithNotify(ref _startLevelWidth, value, "StartLevelWidth");
		}
	}

	public string ActualStep
	{
		get
		{
			return _actualStep;
		}
		set
		{
			SetPropertyWithNotify(ref _actualStep, value, "ActualStep");
		}
	}

	public IMultiPassWeldingLayout WeldingLayout
	{
		get
		{
			return _weldingLayout;
		}
		set
		{
			SetPropertyWithNotify(ref _weldingLayout, value, "WeldingLayout");
		}
	}

	public int AutoRowCount
	{
		get
		{
			return _autoRowCount;
		}
		set
		{
			SetPropertyWithNotify(ref _autoRowCount, value, "AutoRowCount");
		}
	}

	public int AutoPosition
	{
		get
		{
			return _autoPosition;
		}
		set
		{
			SetPropertyWithNotify(ref _autoPosition, value, "AutoPosition");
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

	public bool IsAutoRowCountChangable
	{
		get
		{
			return _isAutoRowCountChangable;
		}
		set
		{
			SetPropertyWithNotify(ref _isAutoRowCountChangable, value, "IsAutoRowCountChangable");
		}
	}

	public bool IsAutoModeAwaiting
	{
		get
		{
			return _isAutoModeAwaiting;
		}
		set
		{
			SetPropertyWithNotify(ref _isAutoModeAwaiting, value, "IsAutoModeAwaiting");
		}
	}

	public int ManualRowCount
	{
		get
		{
			return _manualRowCount;
		}
		set
		{
			SetPropertyWithNotify(ref _manualRowCount, value, "ManualRowCount");
		}
	}

	public int CurrentManualPosition
	{
		get
		{
			return _manualPosition;
		}
		set
		{
			SetPropertyWithNotify(ref _manualPosition, value, "CurrentManualPosition");
		}
	}

	public ICommand IncAutoRowCountCommand
	{
		get
		{
			return _incAutoRowCountCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _incAutoRowCountCommand, value, "IncAutoRowCountCommand");
		}
	}

	public ICommand DecAutoRowCountCommand
	{
		get
		{
			return _decAutoRowCountCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _decAutoRowCountCommand, value, "DecAutoRowCountCommand");
		}
	}

	public MultiPassWeldingType1VM()
	{
		_weldingLayout = DefaultMultiPassWeldingLayout.Instance;
		Mode = MultiPassWeldingMode.Manual;
		_step = DoubleMapping.Range1kType1.Convert(DoubleMapping.Range1kType1.Minimum);
	}

	public void SetAutoState(IMultiPassWeldingAutoState val)
	{
		if (val == null)
		{
			string actualStep = (StartLevelWidth = (CurrentLevel = AvaloniaMessages.Instance.Msg.NoValueType1));
			ActualStep = actualStep;
			WeldingLayout = DefaultMultiPassWeldingLayout.Instance;
			AutoRowCount = 0;
			AutoPosition = 0;
		}
		else
		{
			CurrentLevel = val.CurrentLevel.ToString();
			StartLevelWidth = FormatDouble(val.Width, 2);
			ActualStep = FormatDouble(val.Step, 2);
			WeldingLayout = val.Layout ?? DefaultMultiPassWeldingLayout.Instance;
			AutoRowCount = val.RowCount;
			AutoPosition = val.SequentialPosition;
			IsAutoModeAwaiting = val.CurrentLevel == 0;
		}
	}

	public void SetIsRowCountChangable(bool val)
	{
		IsAutoRowCountChangable = val;
	}

	public void SetMaxManualPosition(int val)
	{
	}

	public void IncManualRowCount()
	{
		checked
		{
			if (ManualRowCount < DefaultMultiPassWeldingLayout.Instance.Count)
			{
				ManualRowCount++;
			}
		}
	}

	public void DecManualRowCount()
	{
		checked
		{
			if (ManualRowCount > 1)
			{
				ManualRowCount--;
			}
		}
	}

	public void IncManualPosition()
	{
		checked
		{
			if (CurrentManualPosition < ManualRowCount)
			{
				CurrentManualPosition++;
			}
		}
	}

	public void DecManualPosition()
	{
		checked
		{
			if (CurrentManualPosition > 0)
			{
				CurrentManualPosition--;
			}
		}
	}

	private string FormatDouble(double val, int digit)
	{
		if (!DoubleHelper.IsNumber(val))
		{
			return AvaloniaMessages.Instance.Msg.NoValueType1;
		}
		return Convertion.Double2String(val, digit);
	}
}
