using System.ComponentModel;
using Prizma.Base;

namespace SensorPositioner2.Base;

public interface ICameraUI : INotifyPropertyChanged
{
	RectangleInt Region { get; set; }
}
