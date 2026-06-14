using System;
using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class TargetPositionVM : BaseTargetPositionVM, ITargetPosition, INotifyPropertyChanged
{
	private const double Epsilon = 1E-06;

	private bool _isVisible;

	private bool _isSeparateCoordinateLinking;

	private double _manualTargetX;

	private double _manualTargetY;

	private double _currentTargetX;

	private double _currentTargetY;

	private bool _isTargetXChanged;

	private bool _isTargetYChanged;

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			SetPropertyWithNotify(ref _isVisible, value, "IsVisible");
		}
	}

	public bool IsSeparateCoordinateLinking
	{
		get
		{
			return _isSeparateCoordinateLinking;
		}
		set
		{
			SetPropertyWithNotify(ref _isSeparateCoordinateLinking, value, "IsSeparateCoordinateLinking");
		}
	}

	public double ManualTargetX
	{
		get
		{
			return _manualTargetX;
		}
		set
		{
			SetPropertyWithNotify(ref _manualTargetX, value, "ManualTargetX");
			IsTargetXChanged = CheckDifferent(_manualTargetX, _currentTargetX);
		}
	}

	public double ManualTargetY
	{
		get
		{
			return _manualTargetY;
		}
		set
		{
			SetPropertyWithNotify(ref _manualTargetY, value, "ManualTargetY");
			IsTargetYChanged = CheckDifferent(_manualTargetY, _currentTargetY);
		}
	}

	public bool IsTargetXChanged
	{
		get
		{
			return _isTargetXChanged;
		}
		set
		{
			SetPropertyWithNotify(ref _isTargetXChanged, value, "IsTargetXChanged");
		}
	}

	public bool IsTargetYChanged
	{
		get
		{
			return _isTargetYChanged;
		}
		set
		{
			SetPropertyWithNotify(ref _isTargetYChanged, value, "IsTargetYChanged");
		}
	}

	private bool CheckDifferent(double a, double b)
	{
		if (!DoubleHelper.IsNumber(a) || !DoubleHelper.IsNumber(b))
		{
			return !a.Equals(b);
		}
		return Math.Abs(a - b) >= 1E-06;
	}

	public void SetCurrentTargetX(double val)
	{
		_currentTargetX = val;
		ManualTargetX = val;
	}

	public void SetCurrentTargetY(double val)
	{
		_currentTargetY = val;
		ManualTargetY = val;
	}

	public void SetSeparateCoordinateLinking(bool val)
	{
		IsSeparateCoordinateLinking = val;
	}
}
