using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IMultiPassWeldingType2UI : INotifyPropertyChanged
{
	double Position { get; set; }
}
