using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class TargetPositionVM_v2 : BaseTargetPositionVM, ITargetPosition, INotifyPropertyChanged
{
	private bool _isVisible;

	private double _manualTargetX;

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

	public double ManualTargetX
	{
		get
		{
			return _manualTargetX;
		}
		set
		{
			SetPropertyWithNotify(ref _manualTargetX, value, "ManualTargetX");
		}
	}

	public double ManualTargetY
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public void SetCurrentTargetX(double val)
	{
	}

	public void SetCurrentTargetY(double val)
	{
	}

	public void SetSeparateCoordinateLinking(bool val)
	{
	}
}
