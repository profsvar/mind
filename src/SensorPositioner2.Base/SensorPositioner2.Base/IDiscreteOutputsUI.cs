using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IDiscreteOutputsUI : INotifyPropertyChanged
{
	bool AutoMode { get; set; }

	ITargetPosition TargetPosition { get; }

	DiscreteOutputs CurrentManualState { get; }

	void SetCurrentState(DiscreteOutputs val);

	void SetIsAutoModeEnabled(bool val);

	void SetIsManualMovingEnabled(bool val);
}
