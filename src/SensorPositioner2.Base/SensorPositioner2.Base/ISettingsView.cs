using System.ComponentModel;
using System.Windows.Input;

namespace SensorPositioner2.Base;

public interface ISettingsView : INotifyPropertyChanged
{
	IGeneralParamUI GeneralParam { get; }

	IProfileSmootherParamUI ProfileSmootherParam { get; }

	IWidthFilterParamUI WidthFilterParam { get; }

	ILeftCornerParamUI LeftCornerParam { get; }

	IJointWithSpaceParamUI JointWithSpaceParam { get; }

	IJointProjectionParamUI JointProjectionParam { get; }

	IDepthAnalyzerParamUI DepthAnalyzerParam { get; }

	IFlatSurfaceEndParamUI FlatSurfaceEndParam { get; }

	IJointWithoutSpaceParamUI JointWithoutSpaceParam { get; }

	IUniversalJointV1ParamUI UniversalJointV1Param { get; }

	ICornerJointParamUI CornerJointParam { get; }

	IJointTypeVParamUI JointTypeVParam { get; }

	IMultiPassWeldingType1ParamUI MultiPassWeldingType1Param { get; }

	IMultiPassWeldingType2ParamUI MultiPassWeldingType2Param { get; }

	IPointSmootherParamUI PointSmootherParam { get; }

	IPointSmootherParamUI PointSmoother2Param { get; }

	ILinearRegressionParamUI LinearRegressionParam { get; }

	IRandomOutlierFilterParamUI RandomOutlierFilterParam { get; }

	ITcpModbusParamUI TcpModbusParam { get; }

	IDiscreteOutputParamUI DiscreteOutputParam { get; }

	IProfileRecordingParamUI ProfileRecordingParam { get; }

	IWeldingHistoryParamUI WeldingHistoryParam { get; }

	IMotorPCBParamUI MotorPCBParam { get; }

	IParamManagementUI ParamManagementView { get; }

	ICommand CloseCommand { get; set; }

	void SetCurrentProfileType(ProfileType val);

	void SetVisibleMultiPassWeldingType(MultiPassWeldingType val);

	void SetActiveActionTypes(ActionType val);

	void ShowView();

	void HideView();

	void CloseView();
}
