using System;
using System.ComponentModel;
using System.Windows.Input;
using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IMainView : INotifyPropertyChanged
{
	ProfileType CurrentProfileType { get; set; }

	int DesiredHistoryImageHeight { get; set; }

	bool ShowDebugGraphics { get; set; }

	ISensorUI SensorView { get; }

	IReplayUI ReplayView { get; }

	IReplayModeUI ReplayModeView { get; }

	IMotorPCBUI MotorPCBView { get; }

	ITcpModbusUI TcpModbusView { get; }

	IDiscreteOutputsUI DiscreteOutputsView { get; }

	IMultiPassWeldingType1UI MultiPassWeldingType1View { get; }

	IMultiPassWeldingType2UI MultiPassWeldingType2View { get; }

	IDepthAnalyzerUI DepthAnalyzerView { get; }

	IJointWithSpaceUI JointWithSpaceView { get; }

	IJointTypeVUI JointTypeVView { get; }

	IJointWithoutSpaceUI JointWithoutSpaceView { get; }

	ICameraUI CameraView { get; }

	IParamManagementUI ParamManagementView { get; }

	IGraphicElementsView MainGraphicElementsView { get; }

	IImageView MainImageView { get; }

	IWeldingHistoryImageUI WeldingHistoryImageView { get; }

	ICommand OpenSettingsCommand { get; set; }

	ICommand UserClosingCommand { get; set; }

	ICommand ClosingCommand { get; set; }

	event EventHandler ViewShown;

	void SetCaption(string val);

	void SetSensorEnabled(bool val);

	void SetTrackingState(TrackingState val);

	void SetReplayEnabled(bool val);

	void SetReplayModeEnabled(bool val);

	void SetMotorPCBEnabled(bool val);

	void SetTcpModbusEnabled(bool val);

	void SetDiscreteOutputsEnabled(bool val);

	void SetEnabledMultiPassWeldingType(MultiPassWeldingType val);

	void SetSupportedProfileTypes(ProfileType[] val);

	void SetWeldingHistoryImageEnabled(bool val);

	void SetIsCameraType(bool val);

	void SetCustomLocation(Vertex val);

	void SetCustomSize(Vertex val);

	void SetAllowResizing(bool val);

	void SetShowControlButtons(bool val);

	void PreClose();

	void DoClose();
}
