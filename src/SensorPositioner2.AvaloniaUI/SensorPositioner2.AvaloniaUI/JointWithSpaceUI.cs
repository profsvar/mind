using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class JointWithSpaceUI : BaseVM, IJointWithSpaceUI, INotifyPropertyChanged
{
	public int Sensitivity { get; set; }
}
