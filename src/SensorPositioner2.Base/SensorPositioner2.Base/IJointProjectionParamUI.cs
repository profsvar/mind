using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointProjectionParamUI : INotifyPropertyChanged
{
	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	int MinGroupSize { get; set; }

	double Threshold { get; set; }

	double MinHeight { get; set; }
}
