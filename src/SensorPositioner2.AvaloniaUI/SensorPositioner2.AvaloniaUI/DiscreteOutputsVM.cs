using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class DiscreteOutputsVM : BaseVM, IDiscreteOutputsUI, INotifyPropertyChanged
{
	private bool _isVisible;

	private StatusLabelColor _upDriveState;

	private StatusLabelColor _downDriveState;

	private StatusLabelColor _leftDriveState;

	private StatusLabelColor _rightDriveState;

	private bool _autoMode;

	private bool _isAutoModeEnabled;

	private bool _isManualMovingEnabled;

	private DiscreteOutputs _currentManualState;

	public TargetPositionVM TargetPositionVM { get; }

	public ITargetPosition TargetPosition => TargetPositionVM;

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			if (!value)
			{
				TargetPositionVM.IsVisible = false;
			}
			SetPropertyWithNotify(ref _isVisible, value, "IsVisible");
		}
	}

	public StatusLabelColor UpDriveState
	{
		get
		{
			return _upDriveState;
		}
		set
		{
			SetPropertyWithNotify(ref _upDriveState, value, "UpDriveState");
		}
	}

	public StatusLabelColor DownDriveState
	{
		get
		{
			return _downDriveState;
		}
		set
		{
			SetPropertyWithNotify(ref _downDriveState, value, "DownDriveState");
		}
	}

	public StatusLabelColor LeftDriveState
	{
		get
		{
			return _leftDriveState;
		}
		set
		{
			SetPropertyWithNotify(ref _leftDriveState, value, "LeftDriveState");
		}
	}

	public StatusLabelColor RightDriveState
	{
		get
		{
			return _rightDriveState;
		}
		set
		{
			SetPropertyWithNotify(ref _rightDriveState, value, "RightDriveState");
		}
	}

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

	public bool IsAutoModeEnabled
	{
		get
		{
			return _isAutoModeEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _isAutoModeEnabled, value, "IsAutoModeEnabled");
		}
	}

	public bool IsManualMovingEnabled
	{
		get
		{
			return _isManualMovingEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _isManualMovingEnabled, value, "IsManualMovingEnabled");
		}
	}

	public DiscreteOutputs CurrentManualState
	{
		get
		{
			return _currentManualState;
		}
		set
		{
			SetPropertyWithNotify(ref _currentManualState, value, "CurrentManualState");
		}
	}

	private bool ManualUpState
	{
		set
		{
			CurrentManualState = (value ? DiscreteOutputs.Up : DiscreteOutputs.None);
		}
	}

	private bool ManualDownState
	{
		set
		{
			CurrentManualState = (value ? DiscreteOutputs.Down : DiscreteOutputs.None);
		}
	}

	private bool ManualLeftState
	{
		set
		{
			CurrentManualState = (value ? DiscreteOutputs.Left : DiscreteOutputs.None);
		}
	}

	private bool ManualRightState
	{
		set
		{
			CurrentManualState = (value ? DiscreteOutputs.Right : DiscreteOutputs.None);
		}
	}

	public DiscreteOutputsVM()
	{
		TargetPositionVM = new TargetPositionVM();
		_currentManualState = DiscreteOutputs.None;
	}

	public void SetCurrentState(DiscreteOutputs val)
	{
		UpDriveState = ((!val.HasFlag(DiscreteOutputs.Up)) ? StatusLabelColor.Red : StatusLabelColor.Green);
		DownDriveState = ((!val.HasFlag(DiscreteOutputs.Down)) ? StatusLabelColor.Red : StatusLabelColor.Green);
		LeftDriveState = ((!val.HasFlag(DiscreteOutputs.Left)) ? StatusLabelColor.Red : StatusLabelColor.Green);
		RightDriveState = ((!val.HasFlag(DiscreteOutputs.Right)) ? StatusLabelColor.Red : StatusLabelColor.Green);
	}

	public void SetIsAutoModeEnabled(bool val)
	{
		IsAutoModeEnabled = val;
	}

	public void SetIsManualMovingEnabled(bool val)
	{
		IsManualMovingEnabled = val;
	}
}
