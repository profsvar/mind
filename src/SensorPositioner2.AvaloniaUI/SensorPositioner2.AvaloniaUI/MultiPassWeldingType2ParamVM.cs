using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MultiPassWeldingType2ParamVM : BaseVM, IMultiPassWeldingType2ParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private double _position;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _isEnabled, value, "IsEnabled");
		}
	}

	public double Position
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
}
