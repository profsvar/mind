using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class JointTypeVVM : BaseVM, IJointTypeVUI, INotifyPropertyChanged
{
	private string _weldableWidth;

	private double _weldingTorchGap;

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

	public string WeldableWidth
	{
		get
		{
			return _weldableWidth;
		}
		set
		{
			SetPropertyWithNotify(ref _weldableWidth, value, "WeldableWidth");
		}
	}

	public void SetWeldableWidth(double val)
	{
		WeldableWidth = FormatWidth(val);
	}

	private static string FormatWidth(double val)
	{
		if (!DoubleHelper.IsNumber(val))
		{
			return AvaloniaMessages.Instance.Msg.NoValueType1;
		}
		return $"{val:F2}";
	}
}
