using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MultiPassWeldingType2VM : BaseVM, IMultiPassWeldingType2UI, INotifyPropertyChanged
{
	private double _position;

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
