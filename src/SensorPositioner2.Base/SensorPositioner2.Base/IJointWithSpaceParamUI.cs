using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IJointWithSpaceParamUI : INotifyPropertyChanged
{
	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	int MaxSegments { get; set; }

	int MinGroupSize { get; set; }

	double Threshold { get; set; }

	double MinInterval { get; set; }

	LocationType LocationType { get; set; }

	bool FallbackHeightEnabled { get; set; }

	int NumOfPointsToAverageOut { get; set; }

	bool LocalizedSearchEnabled { get; set; }

	double LocalizedSearchRange { get; set; }
}
