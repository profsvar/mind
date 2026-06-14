namespace SensorPositioner2.Base;

public interface ITcpModbusUI
{
	ITargetPosition TargetPosition { get; }

	void SetServerState(bool val);

	void SetExternalWidth(double val);

	void SetExternalHeight(double val);

	void SetExternalPosition(double val);
}
