using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface ITcpModbusParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	ModbusCoordinateSystem CoordinateSystem { get; set; }
}
