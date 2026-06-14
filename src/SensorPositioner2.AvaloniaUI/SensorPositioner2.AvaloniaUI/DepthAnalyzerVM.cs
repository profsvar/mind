using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class DepthAnalyzerVM : BaseVM, IDepthAnalyzerUI, INotifyPropertyChanged
{
	private StatusLabelColor _isAtCenter;

	private string _avgBaseLineAngle;

	private string _currentDepth;

	private string _effectiveLeftSidewallAngle;

	private string _effectiveRightSidewallAngle;

	private double _leftSidewallAngle;

	private double _rightSidewallAngle;

	private double _weldingTorchGap;

	private double _leftEdgeGap;

	private double _rightEdgeGap;

	private double _weldingWireDiameter;

	private LocationType _locationType;

	public StatusLabelColor IsAtCenter
	{
		get
		{
			return _isAtCenter;
		}
		set
		{
			SetPropertyWithNotify(ref _isAtCenter, value, "IsAtCenter");
		}
	}

	public string AvgBaseLineAngle
	{
		get
		{
			return _avgBaseLineAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _avgBaseLineAngle, value, "AvgBaseLineAngle");
		}
	}

	public string CurrentDepth
	{
		get
		{
			return _currentDepth;
		}
		set
		{
			SetPropertyWithNotify(ref _currentDepth, value, "CurrentDepth");
		}
	}

	public string EffectiveLeftSidewallAngle
	{
		get
		{
			return _effectiveLeftSidewallAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _effectiveLeftSidewallAngle, value, "EffectiveLeftSidewallAngle");
		}
	}

	public string EffectiveRightSidewallAngle
	{
		get
		{
			return _effectiveRightSidewallAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _effectiveRightSidewallAngle, value, "EffectiveRightSidewallAngle");
		}
	}

	public double LeftSidewallAngle
	{
		get
		{
			return _leftSidewallAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _leftSidewallAngle, value, "LeftSidewallAngle");
		}
	}

	public double RightSidewallAngle
	{
		get
		{
			return _rightSidewallAngle;
		}
		set
		{
			SetPropertyWithNotify(ref _rightSidewallAngle, value, "RightSidewallAngle");
		}
	}

	public double WeldingTorchGap
	{
		get
		{
			return _weldingTorchGap;
		}
		set
		{
			SetPropertyWithNotify(ref _weldingTorchGap, value, "WeldingTorchGap");
		}
	}

	public double LeftEdgeGap
	{
		get
		{
			return _leftEdgeGap;
		}
		set
		{
			SetPropertyWithNotify(ref _leftEdgeGap, value, "LeftEdgeGap");
		}
	}

	public double RightEdgeGap
	{
		get
		{
			return _rightEdgeGap;
		}
		set
		{
			SetPropertyWithNotify(ref _rightEdgeGap, value, "RightEdgeGap");
		}
	}

	public double WeldingWireDiameter
	{
		get
		{
			return _weldingWireDiameter;
		}
		set
		{
			SetPropertyWithNotify(ref _weldingWireDiameter, value, "WeldingWireDiameter");
		}
	}

	public LocationType LocationType
	{
		get
		{
			return _locationType;
		}
		set
		{
			SetPropertyWithNotify(ref _locationType, value, "LocationType");
		}
	}

	public void SetAtCenterStatus(bool val)
	{
		IsAtCenter = ((!val) ? StatusLabelColor.Red : StatusLabelColor.Green);
	}

	public void SetAvgBaseLineAngle(double val)
	{
		AvgBaseLineAngle = FormatAngle(val);
	}

	public void SetCurrentDepth(double val)
	{
		CurrentDepth = FormatDepth(val);
	}

	public void SetEffectiveLeftSidewallAngle(double val)
	{
		EffectiveLeftSidewallAngle = FormatAngle(val);
	}

	public void SetEffectiveRightSidewallAngle(double val)
	{
		EffectiveRightSidewallAngle = FormatAngle(val);
	}

	private static string FormatDepth(double val)
	{
		if (!DoubleHelper.IsNumber(val))
		{
			return AvaloniaMessages.Instance.Msg.NoValueType1;
		}
		return $"{val:F2}";
	}

	private static string FormatAngle(double val)
	{
		if (!DoubleHelper.IsNumber(val))
		{
			return AvaloniaMessages.Instance.Msg.NoValueType1;
		}
		return $"{val:F1}";
	}
}
