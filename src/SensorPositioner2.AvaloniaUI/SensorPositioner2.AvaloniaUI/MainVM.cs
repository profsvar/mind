using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using Avalonia.Controls;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MainVM : BaseVM, IMainView, INotifyPropertyChanged
{
	private ProfileType _currentProfileType;

	private List<ProfileType> _supportedProfileTypes;

	private MultiPassWeldingType _enabledMultiPassWeldingType;

	private StatusLabelColor _trackingStateColor;

	private int _desiredHistoryImageHeight;

	private string _caption;

	private double _width;

	private double _height;

	private bool _isVisible;

	private bool _isHistoryImageEnabled;

	private bool _isCameraMode;

	private bool _canResize;

	private bool _showControlButtons;

	private bool _showDebugGraphics;

	private bool _isCloseRequested;

	private Vertex? _location;

	private WindowStartupLocation _startupLocation;

	private ICommand _openSettingsCommand;

	private ICommand _userClosingCommand;

	private ICommand _closingCommand;

	public SettingsVM Settings { get; }

	public SensorVM SensorVM { get; }

	public ReplayModeVM ReplayModeVM { get; }

	public ReplayVM ReplayVM { get; }

	public MotorPCBVM MotorPCBVM { get; }

	public TcpModbusVM TcpModbusVM { get; }

	public DiscreteOutputsVM DiscreteOutputsVM { get; }

	public DepthAnalyzerVM DepthAnalyzerVM { get; }

	public JointTypeVVM JointTypeVVM { get; }

	public JointWithoutSpaceVM JointWithoutSpaceVM { get; }

	public MultiPassWeldingType1VM MultiPassWeldingType1VM { get; }

	public MultiPassWeldingType2VM MultiPassWeldingType2VM { get; }

	public MainGraphicElementsVM MainGraphicElementsVM { get; }

	public VideoFrameVM WeldingHistoryVideoFrameVM { get; }

	public ParamManagementVM ParamManagementVM { get; }

	public MainImageVM MainImageVM { get; }

	public CameraVM CameraVM { get; }

	public TraceVM TraceVM { get; }

	public ISensorUI SensorView => SensorVM;

	public IReplayUI ReplayView => ReplayVM;

	public IReplayModeUI ReplayModeView => ReplayModeVM;

	public IMotorPCBUI MotorPCBView => MotorPCBVM;

	public ITcpModbusUI TcpModbusView => TcpModbusVM;

	public IDiscreteOutputsUI DiscreteOutputsView => DiscreteOutputsVM;

	public IMultiPassWeldingType1UI MultiPassWeldingType1View => MultiPassWeldingType1VM;

	public IMultiPassWeldingType2UI MultiPassWeldingType2View => MultiPassWeldingType2VM;

	public IDepthAnalyzerUI DepthAnalyzerView => DepthAnalyzerVM;

	public IJointWithSpaceUI JointWithSpaceView { get; }

	public IJointTypeVUI JointTypeVView => JointTypeVVM;

	public IJointWithoutSpaceUI JointWithoutSpaceView => JointWithoutSpaceVM;

	public IGraphicElementsView MainGraphicElementsView => MainGraphicElementsVM;

	public IParamManagementUI ParamManagementView => ParamManagementVM;

	public IImageView MainImageView => MainImageVM;

	public ICameraUI CameraView => CameraVM;

	public IWeldingHistoryImageUI WeldingHistoryImageView => WeldingHistoryVideoFrameVM;

	public ProfileType CurrentProfileType
	{
		get
		{
			return _currentProfileType;
		}
		set
		{
			SetPropertyWithNotify(ref _currentProfileType, value, "CurrentProfileType");
		}
	}

	public StatusLabelColor TrackingStateColor
	{
		get
		{
			return _trackingStateColor;
		}
		set
		{
			SetPropertyWithNotify(ref _trackingStateColor, value, "TrackingStateColor");
		}
	}

	public bool ShowDebugGraphics
	{
		get
		{
			return _showDebugGraphics;
		}
		set
		{
			SetPropertyWithNotify(ref _showDebugGraphics, value, "ShowDebugGraphics");
		}
	}

	public List<ProfileType> SupportedProfileTypes
	{
		get
		{
			return _supportedProfileTypes;
		}
		set
		{
			_supportedProfileTypes = value;
			NotifyPropertyChanged("SupportedProfileTypes");
		}
	}

	public int DesiredHistoryImageHeight
	{
		get
		{
			return _desiredHistoryImageHeight;
		}
		set
		{
			if (SetPropertyWithNotify(ref _desiredHistoryImageHeight, value, "DesiredHistoryImageHeight") && _isHistoryImageEnabled)
			{
				NotifyPropertyChanged("HistoryImageHeight");
			}
		}
	}

	public int HistoryImageHeight
	{
		get
		{
			if (!_isHistoryImageEnabled)
			{
				return 0;
			}
			return DesiredHistoryImageHeight;
		}
		set
		{
			if (_isHistoryImageEnabled)
			{
				DesiredHistoryImageHeight = value;
			}
		}
	}

	public int HistoryImageSeparatorHeight
	{
		get
		{
			if (!_isHistoryImageEnabled)
			{
				return 0;
			}
			return 4;
		}
	}

	public string Caption
	{
		get
		{
			return _caption;
		}
		set
		{
			SetPropertyWithNotify(ref _caption, value, "Caption");
		}
	}

	public double Width
	{
		get
		{
			return _width;
		}
		set
		{
			SetPropertyWithNotify(ref _width, value, "Width");
		}
	}

	public double Height
	{
		get
		{
			return _height;
		}
		set
		{
			SetPropertyWithNotify(ref _height, value, "Height");
		}
	}

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			if (SetPropertyWithNotify(ref _isVisible, value, "IsVisible") && value)
			{
				this.ViewShown?.Invoke(this, EventArgs.Empty);
				OpenSettingsCommand?.Execute(null);
			}
		}
	}

	public bool IsCameraMode
	{
		get
		{
			return _isCameraMode;
		}
		set
		{
			SetPropertyWithNotify(ref _isCameraMode, value, "IsCameraMode");
		}
	}

	public bool CanResize
	{
		get
		{
			return _canResize;
		}
		set
		{
			SetPropertyWithNotify(ref _canResize, value, "CanResize");
		}
	}

	public bool ShowControlButtons
	{
		get
		{
			return _showControlButtons;
		}
		set
		{
			SetPropertyWithNotify(ref _showControlButtons, value, "ShowControlButtons");
		}
	}

	public MultiPassWeldingType EnabledMultiPassWeldingType
	{
		get
		{
			return _enabledMultiPassWeldingType;
		}
		set
		{
			SetPropertyWithNotify(ref _enabledMultiPassWeldingType, value, "EnabledMultiPassWeldingType");
		}
	}

	public Vertex? Location
	{
		get
		{
			return _location;
		}
		set
		{
			SetPropertyWithNotify(ref _location, value, "Location");
		}
	}

	public WindowStartupLocation StartupLocation
	{
		get
		{
			return _startupLocation;
		}
		set
		{
			SetPropertyWithNotify(ref _startupLocation, value, "StartupLocation");
		}
	}

	public bool IsCloseRequested
	{
		get
		{
			return _isCloseRequested;
		}
		set
		{
			SetPropertyWithNotify(ref _isCloseRequested, value, "IsCloseRequested");
		}
	}

	public ICommand OpenSettingsCommand
	{
		get
		{
			return _openSettingsCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _openSettingsCommand, value, "OpenSettingsCommand");
		}
	}

	public ICommand UserClosingCommand
	{
		get
		{
			return _userClosingCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _userClosingCommand, value, "UserClosingCommand");
		}
	}

	public ICommand ClosingCommand
	{
		get
		{
			return _closingCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _closingCommand, value, "ClosingCommand");
		}
	}

	public event EventHandler ViewShown;

	public MainVM(int clientID)
	{
		TraceVM = new TraceVM();
		_isVisible = false;
		_canResize = true;
		_width = 1006.0;
		_height = 749.0;
		_supportedProfileTypes = new List<ProfileType>(0);
		_currentProfileType = ProfileType.Invalid;
		_startupLocation = WindowStartupLocation.CenterScreen;
		Settings = new SettingsVM();
		SensorVM = new SensorVM();
		ReplayModeVM = new ReplayModeVM();
		ReplayVM = new ReplayVM();
		MotorPCBVM = new MotorPCBVM();
		TcpModbusVM = new TcpModbusVM(clientID);
		DiscreteOutputsVM = new DiscreteOutputsVM();
		DepthAnalyzerVM = new DepthAnalyzerVM();
		JointTypeVVM = new JointTypeVVM();
		JointWithoutSpaceVM = new JointWithoutSpaceVM();
		MultiPassWeldingType1VM = new MultiPassWeldingType1VM();
		MultiPassWeldingType2VM = new MultiPassWeldingType2VM();
		MainGraphicElementsVM = new MainGraphicElementsVM();
		WeldingHistoryVideoFrameVM = new VideoFrameVM();
		ParamManagementVM = new ParamManagementVM();
		MainImageVM = new MainImageVM();
		CameraVM = new CameraVM();
		JointWithSpaceView = new JointWithSpaceUI();
	}

	public void DoClose()
	{
		IsCloseRequested = true;
		WeldingHistoryVideoFrameVM.Dispose();
	}

	public void PreClose()
	{
		IsVisible = false;
		TraceVM.Dispose();
	}

	public void SetAllowResizing(bool val)
	{
		CanResize = val;
	}

	public void SetCaption(string val)
	{
		Caption = val;
	}

	public void SetCustomLocation(Vertex val)
	{
		StartupLocation = WindowStartupLocation.Manual;
		Location = val;
	}

	public void SetCustomSize(Vertex val)
	{
		Width = val.X;
		Height = val.Y;
	}

	public void SetShowControlButtons(bool val)
	{
		ShowControlButtons = val;
	}

	public void SetDiscreteOutputsEnabled(bool val)
	{
		DiscreteOutputsVM.IsVisible = val;
	}

	public void SetIsCameraType(bool val)
	{
		IsCameraMode = val;
	}

	public void SetMotorPCBEnabled(bool val)
	{
		MotorPCBVM.IsVisible = val;
	}

	public void SetEnabledMultiPassWeldingType(MultiPassWeldingType val)
	{
		EnabledMultiPassWeldingType = val;
	}

	public void SetReplayEnabled(bool val)
	{
		ReplayVM.IsVisible = val;
	}

	public void SetReplayModeEnabled(bool val)
	{
		ReplayModeVM.IsVisible = val;
	}

	public void SetSensorEnabled(bool val)
	{
		SensorVM.IsVisible = val;
	}

	public void SetTrackingState(TrackingState val)
	{
		TrackingStateColor = val switch
		{
			TrackingState.Good => StatusLabelColor.Green, 
			TrackingState.PositionNotDetected => StatusLabelColor.Yellow, 
			_ => StatusLabelColor.Red, 
		};
	}

	public void SetSupportedProfileTypes(ProfileType[] val)
	{
		if (val == null)
		{
			throw new ArgumentNullException();
		}
		ProfileType currentProfileType = CurrentProfileType;
		SupportedProfileTypes = new List<ProfileType>(val);
		CurrentProfileType = currentProfileType;
	}

	public void SetTcpModbusEnabled(bool val)
	{
		TcpModbusVM.IsVisible = val;
	}

	public void SetWeldingHistoryImageEnabled(bool val)
	{
		if (_isHistoryImageEnabled != val)
		{
			_isHistoryImageEnabled = val;
			NotifyPropertyChanged("HistoryImageSeparatorHeight");
			NotifyPropertyChanged("HistoryImageHeight");
		}
	}
}
