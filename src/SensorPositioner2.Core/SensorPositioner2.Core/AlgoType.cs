namespace SensorPositioner2.Core;

internal enum AlgoType
{
	ContextLoader = 1,
	ProfileSmoother,
	WidthFilter,
	LeftCorner,
	JointWithSpace,
	JointProjection,
	DepthAnalyzer,
	FlatSurfaceEnd,
	JointWithoutSpace,
	UniversalJointV1,
	CornerJoint,
	JointTypeV,
	PointSmootherBeginning,
	PointSmootherEnding,
	LinearRegression,
	RandomOutlierFilter
}
