using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class TcpModbusVM : BaseVM, ITcpModbusUI
{
	private readonly Action<bool> SetTargetPositionVisibility;

	private bool _isVisible;

	private bool _isTargetPositionVisible;

	private StatusLabelColor _serverState;

	private string _widthCoordinate;

	private string _heightCoordinate;

	private string _positionCoordinate;

	public TargetPositionVM TargetPositionVM { get; }

	public TargetPositionVM_v2 TargetPositionVM_v2 { get; }

	public ITargetPosition TargetPosition { get; }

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
				IsTargetPositionVisible = false;
			}
			SetPropertyWithNotify(ref _isVisible, value, "IsVisible");
		}
	}

	public bool IsTargetPositionVisible
	{
		get
		{
			return _isTargetPositionVisible;
		}
		set
		{
			SetPropertyWithNotify(ref _isTargetPositionVisible, value, "IsTargetPositionVisible");
			SetTargetPositionVisibility(value);
		}
	}

	public StatusLabelColor ServerState
	{
		get
		{
			return _serverState;
		}
		set
		{
			SetPropertyWithNotify(ref _serverState, value, "ServerState");
		}
	}

	public string WidthCoordinate
	{
		get
		{
			return _widthCoordinate;
		}
		set
		{
			SetPropertyWithNotify(ref _widthCoordinate, value, "WidthCoordinate");
		}
	}

	public string HeightCoordinate
	{
		get
		{
			return _heightCoordinate;
		}
		set
		{
			SetPropertyWithNotify(ref _heightCoordinate, value, "HeightCoordinate");
		}
	}

	public string PositionCoordinate
	{
		get
		{
			return _positionCoordinate;
		}
		set
		{
			SetPropertyWithNotify(ref _positionCoordinate, value, "PositionCoordinate");
		}
	}

	public TcpModbusVM(int clientID)
	{
		TargetPositionVM = new TargetPositionVM();
		TargetPositionVM_v2 = new TargetPositionVM_v2();
		if (clientID == 5)
		{
			TargetPosition = TargetPositionVM_v2;
			SetTargetPositionVisibility = delegate(bool v)
			{
				TargetPositionVM_v2.IsVisible = v;
			};
		}
		else
		{
			TargetPosition = TargetPositionVM;
			SetTargetPositionVisibility = delegate(bool v)
			{
				TargetPositionVM.IsVisible = v;
			};
		}
	}

	public void SetExternalWidth(double val)
	{
		WidthCoordinate = FormatCoordinate(val);
	}

	public void SetExternalHeight(double val)
	{
		HeightCoordinate = FormatCoordinate(val);
	}

	public void SetExternalPosition(double val)
	{
		PositionCoordinate = FormatCoordinate(val);
	}

	public void SetServerState(bool val)
	{
		ServerState = ((!val) ? StatusLabelColor.Red : StatusLabelColor.Green);
	}

	private static string FormatCoordinate(double val)
	{
		if (!DoubleHelper.IsNumber(val))
		{
			return AvaloniaMessages.Instance.Msg.NoValueType1;
		}
		return $"{val:F2}";
	}
}
