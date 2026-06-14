using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class TcpModbusParamVM : BaseVM, ITcpModbusParamUI, INotifyPropertyChanged
{
	private ModbusCoordinateSystem _coordinateSystem;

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

	public ModbusCoordinateSystem CoordinateSystem
	{
		get
		{
			return _coordinateSystem;
		}
		set
		{
			SetPropertyWithNotify(ref _coordinateSystem, value, "CoordinateSystem");
		}
	}
}
