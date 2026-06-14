using System.ComponentModel;
using System.Windows.Input;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class SettingsVM : BaseVM, ISettingsView, INotifyPropertyChanged
{
	private ActionType _visibleActionParam;

	private MultiPassWeldingType _visibleMultiPassWeldingParam;

	private ICommand _closeCommand;

	public ProfileSmootherParamVM ProfileSmootherParamVM { get; }

	public WidthFilterParamVM WidthFilterParamVM { get; }

	public PointSmootherParamVM PointSmootherParamVM { get; }

	public PointSmootherParamVM PointSmoother2ParamVM { get; }

	public LinearRegressionParamVM LinearRegressionParamVM { get; }

	public RandomOutlierFilterParamVM RandomOutlierFilterParamVM { get; }

	public MultiPassWeldingType1ParamVM MultiPassWeldingType1ParamVM { get; }

	public MultiPassWeldingType2ParamVM MultiPassWeldingType2ParamVM { get; }

	public TcpModbusParamVM TcpModbusParamVM { get; }

	public DiscreteOutputParamVM DiscreteOutputParamVM { get; }

	public WeldingHistoryParamVM WeldingHistoryParamVM { get; }

	public ProfileRecordingParamVM ProfileRecordingParamVM { get; }

	public MotorPCBParamVM MotorPCBParamVM { get; }

	public GeneralParamVM GeneralParamVM { get; }

	public JointProjectionParamVM JointProjectionParamVM { get; }

	public FlatSurfaceEndParamVM FlatSurfaceEndParamVM { get; }

	public UniversalJointV1ParamVM UniversalJointV1ParamVM { get; }

	public CornerJointParamVM CornerJointParamVM { get; }

	public LeftCornerParamVM LeftCornerParamVM { get; }

	public JointWithSpaceParamVM JointWithSpaceParamVM { get; }

	public DepthAnalyzerParamVM DepthAnalyzerParamVM { get; }

	public JointWithoutSpaceParamVM JointWithoutSpaceParamVM { get; }

	public JointTypeVParamVM JointTypeVParamVM { get; }

	public ParamManagementVM ParamManagementVM { get; }

	public IGeneralParamUI GeneralParam => GeneralParamVM;

	public IProfileSmootherParamUI ProfileSmootherParam => ProfileSmootherParamVM;

	public IWidthFilterParamUI WidthFilterParam => WidthFilterParamVM;

	public ILeftCornerParamUI LeftCornerParam => LeftCornerParamVM;

	public IJointWithSpaceParamUI JointWithSpaceParam => JointWithSpaceParamVM;

	public IJointProjectionParamUI JointProjectionParam => JointProjectionParamVM;

	public IDepthAnalyzerParamUI DepthAnalyzerParam => DepthAnalyzerParamVM;

	public IFlatSurfaceEndParamUI FlatSurfaceEndParam => FlatSurfaceEndParamVM;

	public IJointWithoutSpaceParamUI JointWithoutSpaceParam => JointWithoutSpaceParamVM;

	public IUniversalJointV1ParamUI UniversalJointV1Param => UniversalJointV1ParamVM;

	public ICornerJointParamUI CornerJointParam => CornerJointParamVM;

	public IJointTypeVParamUI JointTypeVParam => JointTypeVParamVM;

	public IMultiPassWeldingType1ParamUI MultiPassWeldingType1Param => MultiPassWeldingType1ParamVM;

	public IMultiPassWeldingType2ParamUI MultiPassWeldingType2Param => MultiPassWeldingType2ParamVM;

	public IPointSmootherParamUI PointSmootherParam => PointSmootherParamVM;

	public IPointSmootherParamUI PointSmoother2Param => PointSmoother2ParamVM;

	public ILinearRegressionParamUI LinearRegressionParam => LinearRegressionParamVM;

	public IRandomOutlierFilterParamUI RandomOutlierFilterParam => RandomOutlierFilterParamVM;

	public ITcpModbusParamUI TcpModbusParam => TcpModbusParamVM;

	public IDiscreteOutputParamUI DiscreteOutputParam => DiscreteOutputParamVM;

	public IProfileRecordingParamUI ProfileRecordingParam => ProfileRecordingParamVM;

	public IWeldingHistoryParamUI WeldingHistoryParam => WeldingHistoryParamVM;

	public IMotorPCBParamUI MotorPCBParam => MotorPCBParamVM;

	public IParamManagementUI ParamManagementView => ParamManagementVM;

	public ActionType VisibleActionParam
	{
		get
		{
			return _visibleActionParam;
		}
		set
		{
			SetPropertyWithNotify(ref _visibleActionParam, value, "VisibleActionParam");
		}
	}

	public MultiPassWeldingType VisibleMultiPassWeldingParam
	{
		get
		{
			return _visibleMultiPassWeldingParam;
		}
		set
		{
			SetPropertyWithNotify(ref _visibleMultiPassWeldingParam, value, "VisibleMultiPassWeldingParam");
		}
	}

	public ICommand CloseCommand
	{
		get
		{
			return _closeCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _closeCommand, value, "CloseCommand");
		}
	}

	public SettingsVM()
	{
		ProfileSmootherParamVM = new ProfileSmootherParamVM();
		WidthFilterParamVM = new WidthFilterParamVM();
		PointSmootherParamVM = new PointSmootherParamVM();
		PointSmoother2ParamVM = new PointSmootherParamVM();
		LinearRegressionParamVM = new LinearRegressionParamVM();
		RandomOutlierFilterParamVM = new RandomOutlierFilterParamVM();
		MultiPassWeldingType1ParamVM = new MultiPassWeldingType1ParamVM();
		MultiPassWeldingType2ParamVM = new MultiPassWeldingType2ParamVM();
		TcpModbusParamVM = new TcpModbusParamVM();
		DiscreteOutputParamVM = new DiscreteOutputParamVM();
		WeldingHistoryParamVM = new WeldingHistoryParamVM();
		ProfileRecordingParamVM = new ProfileRecordingParamVM();
		MotorPCBParamVM = new MotorPCBParamVM();
		GeneralParamVM = new GeneralParamVM();
		JointProjectionParamVM = new JointProjectionParamVM();
		FlatSurfaceEndParamVM = new FlatSurfaceEndParamVM();
		UniversalJointV1ParamVM = new UniversalJointV1ParamVM();
		CornerJointParamVM = new CornerJointParamVM();
		LeftCornerParamVM = new LeftCornerParamVM();
		JointWithSpaceParamVM = new JointWithSpaceParamVM();
		DepthAnalyzerParamVM = new DepthAnalyzerParamVM();
		JointWithoutSpaceParamVM = new JointWithoutSpaceParamVM();
		JointTypeVParamVM = new JointTypeVParamVM();
		ParamManagementVM = new ParamManagementVM();
	}

	public void CloseView()
	{
	}

	public void HideView()
	{
	}

	public void SetCurrentProfileType(ProfileType val)
	{
	}

	public void SetVisibleMultiPassWeldingType(MultiPassWeldingType val)
	{
		VisibleMultiPassWeldingParam = val;
	}

	public void SetActiveActionTypes(ActionType val)
	{
		VisibleActionParam = val;
	}

	public void ShowView()
	{
	}
}
