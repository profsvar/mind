using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class JointWithoutSpaceVM : BaseVM, IJointWithoutSpaceUI, INotifyPropertyChanged
{
	private string _position;

	public string Position
	{
		get
		{
			return _position;
		}
		set
		{
			SetPropertyWithNotify(ref _position, value, "Position");
		}
	}

	public void SetPosition(double val)
	{
		Position = FormatPosition(val);
	}

	private static string FormatPosition(double val)
	{
		if (!DoubleHelper.IsNumber(val))
		{
			return AvaloniaMessages.Instance.Msg.NoValueType1;
		}
		return $"{val:F2}";
	}
}
