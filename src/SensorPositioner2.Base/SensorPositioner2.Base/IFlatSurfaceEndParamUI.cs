using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IFlatSurfaceEndParamUI : INotifyPropertyChanged
{
	bool IsSurfaceAtTheLeft { get; set; }

	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	int MinGroupSize { get; set; }

	double Threshold { get; set; }

	int OutliersCount { get; set; }
}
