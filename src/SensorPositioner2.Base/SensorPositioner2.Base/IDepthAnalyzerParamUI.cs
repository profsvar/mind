using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IDepthAnalyzerParamUI : INotifyPropertyChanged
{
	int SegmentSize { get; set; }

	double SegmentThreshold { get; set; }

	int MinGroupSize { get; set; }

	double Threshold { get; set; }

	double LeftSidewallAngle { get; set; }

	double RightSidewallAngle { get; set; }

	double SidewallThreshold { get; set; }

	double SidewallAngleTolerance { get; set; }

	double BottomSearchRadius { get; set; }

	double SidewallDisregardZone { get; set; }

	double WeldingTorchGap { get; set; }

	LocationType LocationType { get; set; }

	double CentralZoneTolerance { get; set; }

	double LeftEdgeGap { get; set; }

	double RightEdgeGap { get; set; }
}
