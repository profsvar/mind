using System.Windows.Input;

namespace SensorPositioner2.AvaloniaUI;

internal class BaseTargetPositionVM : BaseVM
{
	private ICommand _targetXByCurrentCommand;

	private ICommand _targetYByCurrentCommand;

	private ICommand _targetByCurrentCommand;

	private ICommand _clearTargetXCommand;

	private ICommand _clearTargetYCommand;

	private ICommand _clearTargetCommand;

	private ICommand _correctTargetXCommand;

	private ICommand _correctTargetYCommand;

	public ICommand TargetXByCurrentCommand
	{
		get
		{
			return _targetXByCurrentCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _targetXByCurrentCommand, value, "TargetXByCurrentCommand");
		}
	}

	public ICommand TargetYByCurrentCommand
	{
		get
		{
			return _targetYByCurrentCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _targetYByCurrentCommand, value, "TargetYByCurrentCommand");
		}
	}

	public ICommand TargetByCurrentCommand
	{
		get
		{
			return _targetByCurrentCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _targetByCurrentCommand, value, "TargetByCurrentCommand");
		}
	}

	public ICommand ClearTargetXCommand
	{
		get
		{
			return _clearTargetXCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _clearTargetXCommand, value, "ClearTargetXCommand");
		}
	}

	public ICommand ClearTargetYCommand
	{
		get
		{
			return _clearTargetYCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _clearTargetYCommand, value, "ClearTargetYCommand");
		}
	}

	public ICommand ClearTargetCommand
	{
		get
		{
			return _clearTargetCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _clearTargetCommand, value, "ClearTargetCommand");
		}
	}

	public ICommand CorrectTargetXCommand
	{
		get
		{
			return _correctTargetXCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _correctTargetXCommand, value, "CorrectTargetXCommand");
		}
	}

	public ICommand CorrectTargetYCommand
	{
		get
		{
			return _correctTargetYCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _correctTargetYCommand, value, "CorrectTargetYCommand");
		}
	}
}
