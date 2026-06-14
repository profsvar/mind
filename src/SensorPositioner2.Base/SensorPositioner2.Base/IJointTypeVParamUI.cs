using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointTypeVParamUI : INotifyPropertyChanged
{
	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	int MinGroupSize { get; set; }

	double Threshold { get; set; }

	double WeldingTorchGap { get; set; }

	double LeftEdgeGap { get; set; }

	double RightEdgeGap { get; set; }
}
