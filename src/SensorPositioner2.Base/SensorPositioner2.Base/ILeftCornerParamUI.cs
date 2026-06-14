using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface ILeftCornerParamUI : INotifyPropertyChanged
{
	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	int MinGroupSize { get; set; }

	double Threshold { get; set; }

	double MinWidth { get; set; }

	LocationType LocationType { get; set; }

	bool FallbackHeightEnabled { get; set; }

	int NumOfPointsToAverageOut { get; set; }
}
