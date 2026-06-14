using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface IWeldingHistoryImageUI : IImageView, INotifyPropertyChanged
{
	int Width { get; }

	int Height { get; }

	ICommand ImageClickCommand { get; set; }
}
