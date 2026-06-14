namespace SensorPositioner2.Core;

internal enum ProcessingStateFlags
{
	None = 0,
	StrategyType = 1,
	ProfileType = 2,
	CoordinateSystemVersion = 4,
	UseExtPosAlongTheWeld = 8,
	LinearRegressionEnabled = 0x10,
	PointSmoother1Enabled = 0x20,
	PointSmoother2Enabled = 0x40,
	RandomOutlierFilterEnabled = 0x80
}
