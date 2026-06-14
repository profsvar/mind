using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ProfileRecordingParamVM : BaseVM, IProfileRecordingParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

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
}
