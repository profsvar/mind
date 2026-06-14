using System;

namespace SensorPositioner2.Core;

internal sealed class ParamFactory
{
	private readonly object _locker;

	private readonly IMethodInvoker<int> _notifyInvoker;

	public object Locker => _locker;

	public ParamFactory(object locker, IMethodInvoker<int> notifyInvoker)
	{
		_locker = locker ?? throw new ArgumentNullException();
		_notifyInvoker = notifyInvoker;
	}

	public BaseParam CreateParam(ParamType type)
	{
		Settings currentSettings = Sys.Instance.CurrentSettings;
		return type switch
		{
			ParamType.ProfileSmoother => new ProfileSmootherParam(_locker, _notifyInvoker), 
			ParamType.WidthFilter => new WidthFilterParam(_locker, _notifyInvoker), 
			ParamType.PointSmootherBeginning => new PointSmootherParam(ParamType.PointSmootherBeginning, _locker, _notifyInvoker), 
			ParamType.PointSmootherEnding => new PointSmootherParam(ParamType.PointSmootherEnding, _locker, _notifyInvoker), 
			ParamType.LinearRegression => new LinearRegressionParam(_locker, _notifyInvoker), 
			ParamType.RandomOutlierFilter => new RandomOutlierFilterParam(_locker, _notifyInvoker), 
			ParamType.LeftCorner => new LeftCornerParam(_locker, _notifyInvoker), 
			ParamType.JointWithSpace => new JointWithSpaceParam(_locker, _notifyInvoker), 
			ParamType.JointProjection => new JointProjectionParam(_locker, _notifyInvoker), 
			ParamType.DepthAnalyzer => new DepthAnalyzerParam(_locker, _notifyInvoker), 
			ParamType.FlatSurfaceEnd => new FlatSurfaceEndParam(_locker, _notifyInvoker), 
			ParamType.JointWithoutSpace => new JointWithoutSpaceParam(_locker, _notifyInvoker), 
			ParamType.UniversalJointV1 => new UniversalJointV1Param(_locker, _notifyInvoker), 
			ParamType.CornerJoint => new CornerJointParam(_locker, _notifyInvoker), 
			ParamType.JointTypeV => new JointTypeVParam(_locker, _notifyInvoker), 
			ParamType.DiscreteOutput => new DiscreteOutputParam(_locker, _notifyInvoker), 
			ParamType.TcpModbus => new TcpModbusParam(_locker, _notifyInvoker), 
			ParamType.ProfileRecording => new ProfileRecordingParam(_locker, _notifyInvoker), 
			ParamType.WeldingHistory => new WeldingHistoryParam(_locker, _notifyInvoker), 
			ParamType.MotorPCB => new MotorPCBParam(_locker, _notifyInvoker), 
			ParamType.Camera => new CameraParam(_locker, _notifyInvoker), 
			ParamType.General => new GeneralParam(_locker, _notifyInvoker), 
			ParamType.MultiPassWeldingType1 => new MultiPassWeldingType1Param(currentSettings.IsMultiPassWeldingInverted, _locker, _notifyInvoker), 
			ParamType.MultiPassWeldingType2 => new MultiPassWeldingType2Param(currentSettings.IsMultiPassWeldingInverted, _locker, _notifyInvoker), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
