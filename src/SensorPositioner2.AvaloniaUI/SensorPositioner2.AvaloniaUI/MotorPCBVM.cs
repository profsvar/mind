using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MotorPCBVM : BaseVM, IMotorPCBUI, INotifyPropertyChanged
{
	private bool _isVisible;

	private StatusLabelColor _motorPCBState;

	private StatusLabelColor _vDriveState;

	private StatusLabelColor _hDriveState;

	private bool _autoMode;

	private bool _isAutoModeEnabled;

	private bool _isManualMoveControlsEnabled;

	private MotorPCBVerticalDrive _manualVDrive;

	private MotorPCBHorizontalDrive _manualHDrive;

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

	public StatusLabelColor MotorPCBState
	{
		get
		{
			return _motorPCBState;
		}
		set
		{
			SetPropertyWithNotify(ref _motorPCBState, value, "MotorPCBState");
		}
	}

	public StatusLabelColor VDriveState
	{
		get
		{
			return _vDriveState;
		}
		set
		{
			SetPropertyWithNotify(ref _vDriveState, value, "VDriveState");
		}
	}

	public StatusLabelColor HDriveState
	{
		get
		{
			return _hDriveState;
		}
		set
		{
			SetPropertyWithNotify(ref _hDriveState, value, "HDriveState");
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

	public bool IsManualMoveControlsEnabled
	{
		get
		{
			return _isManualMoveControlsEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _isManualMoveControlsEnabled, value, "IsManualMoveControlsEnabled");
		}
	}

	public MotorPCBHorizontalDrive ManualHDrive
	{
		get
		{
			return _manualHDrive;
		}
		set
		{
			SetPropertyWithNotify(ref _manualHDrive, value, "ManualHDrive");
		}
	}

	public MotorPCBVerticalDrive ManualVDrive
	{
		get
		{
			return _manualVDrive;
		}
		set
		{
			SetPropertyWithNotify(ref _manualVDrive, value, "ManualVDrive");
		}
	}

	private bool ManualUpState
	{
		set
		{
			ManualVDrive = (value ? MotorPCBVerticalDrive.Up : MotorPCBVerticalDrive.None);
		}
	}

	private bool ManualDownState
	{
		set
		{
			ManualVDrive = (value ? MotorPCBVerticalDrive.Down : MotorPCBVerticalDrive.None);
		}
	}

	private bool ManualLeftState
	{
		set
		{
			ManualHDrive = (value ? MotorPCBHorizontalDrive.Left : MotorPCBHorizontalDrive.None);
		}
	}

	private bool ManualRightState
	{
		set
		{
			ManualHDrive = (value ? MotorPCBHorizontalDrive.Right : MotorPCBHorizontalDrive.None);
		}
	}

	public MotorPCBVM()
	{
		TargetPositionVM = new TargetPositionVM();
		_manualVDrive = MotorPCBVerticalDrive.None;
		_manualHDrive = MotorPCBHorizontalDrive.None;
	}

	public void SetDriveStatus(MotorPCBDriveState val)
	{
		VDriveState = ((!val.HasFlag(MotorPCBDriveState.OnVertical)) ? StatusLabelColor.Red : StatusLabelColor.Green);
		HDriveState = ((!val.HasFlag(MotorPCBDriveState.OnHorizontal)) ? StatusLabelColor.Red : StatusLabelColor.Green);
	}

	public void SetIsAutoModeEnabled(bool val)
	{
		IsAutoModeEnabled = val;
	}

	public void SetIsManualMoveControlsEnabled(bool val)
	{
		IsManualMoveControlsEnabled = val;
	}

	public void SetStatus(bool val)
	{
		MotorPCBState = ((!val) ? StatusLabelColor.Red : StatusLabelColor.Green);
	}
}
