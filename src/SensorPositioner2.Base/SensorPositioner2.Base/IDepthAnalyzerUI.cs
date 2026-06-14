using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IDepthAnalyzerUI : INotifyPropertyChanged
{
	double LeftSidewallAngle { get; set; }

	double RightSidewallAngle { get; set; }

	double WeldingTorchGap { get; set; }

	double LeftEdgeGap { get; set; }

	double RightEdgeGap { get; set; }

	double WeldingWireDiameter { get; set; }

	LocationType LocationType { get; set; }

	void SetAvgBaseLineAngle(double val);

	void SetCurrentDepth(double val);

	void SetAtCenterStatus(bool val);

	void SetEffectiveLeftSidewallAngle(double val);

	void SetEffectiveRightSidewallAngle(double val);
}
