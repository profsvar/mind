using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class MainPresenter : IDisposable
{
	private readonly UIFactory _uiFactory;

	private readonly CoordinateConverterManager _coordinateConverterManager;

	private readonly IMainView _view;

	private readonly IContextInvoker _contextInvoker;

	private readonly MainViewBehaviour _viewBehaviour;

	private readonly MainGraphicElementsPresenter _graphicElementsPresenter;

	private readonly SensorPresenter _sensorPresenter;

	private readonly ReplayModePresenter _replayModePresenter;

	private readonly ReplayPresenter _replayPresenter;

	private readonly MainImagePresenter _imagePresenter;

	private readonly MotorPCBPresenter _motorPCBPresenter;

	private readonly TcpModbusPresenter _tcpModbusPresenter;

	private readonly DiscreteOutputsPresenter _discreteOutputsPresenter;

	private readonly DepthAnalyzerPresenter _depthAnalyzerPresenter;

	private readonly JointWithSpacePresenter _jointWithSpacePresenter;

	private readonly JointTypeVPresenter _jointTypeVPresenter;

	private readonly JointWithoutSpacePresenter _jointWithoutSpacePresenter;

	private readonly MultiPassWeldingType1Presenter _multiPassWeldingType1Presenter;

	private readonly MultiPassWeldingType2Presenter _multiPassWeldingType2Presenter;

	private readonly WeldingHistoryImagePresenter _weldingHistoryImagePresenter;

	private readonly List<Action<object, KeyableObjectChangedEventArgs>> _eventHandlers;

	private readonly MotorPCBParam _motorPCBParam;

	private readonly TcpModbusParam _tcpModbusParam;

	private readonly DiscreteOutputParam _discreteOutputsParam;

	private readonly WeldingHistoryParam _weldingHistoryParam;

	private readonly WidthFilterParam _widthFilterParam;

	private readonly CameraPresenter _cameraPresenter;

	private readonly PasswordChangePresenter _passwordChangePresenter;

	private readonly PasswordPresenter _passwordPresenter;

	private readonly ParamManagementPresenter _paramManagementPresenter;

	private readonly ActionType _activeActionTypes;

	private readonly MultiPassWeldingType _multiPassWeldingType;

	private readonly bool _isReplayModeEnabled;

	private readonly Dictionary<int, Action> _shMemActions;

	private SettingsPresenter _settingsPresenter;

	private bool _ignoreView;

	private bool _initialized;

	private Result _currentResult;

	private SettingsPresenter SettingsPresenter
	{
		get
		{
			if (_settingsPresenter == null)
			{
				_settingsPresenter = new SettingsPresenter(_uiFactory.SettingsView, _paramManagementPresenter, _activeActionTypes, _contextInvoker);
			}
			return _settingsPresenter;
		}
	}

	public MainPresenter(UIFactory uiFactory, CoordinateConverterManager coordinateConverterManager)
	{
		if (uiFactory == null || coordinateConverterManager == null)
		{
			throw new ArgumentNullException();
		}
		_uiFactory = uiFactory;
		_coordinateConverterManager = coordinateConverterManager;
		_view = uiFactory.MainView;
		_contextInvoker = new ContextInvoker(uiFactory.Context);
		ParamSource paramSource = Sys.Instance.ParamSource;
		Settings currentSettings = Sys.Instance.CurrentSettings;
		_activeActionTypes = currentSettings.ActiveActionTypes | (ActionType)(-1024);
		_motorPCBParam = paramSource.MotorPCB;
		_tcpModbusParam = paramSource.TcpModbus;
		_discreteOutputsParam = paramSource.DiscreteOutput;
		_weldingHistoryParam = paramSource.WeldingHistory;
		_widthFilterParam = paramSource.WidthFilter;
		_graphicElementsPresenter = new MainGraphicElementsPresenter(_view.MainGraphicElementsView, uiFactory.ResultGraphicElementsFactory);
		_imagePresenter = new MainImagePresenter(_view.MainImageView);
		_depthAnalyzerPresenter = new DepthAnalyzerPresenter(_view.DepthAnalyzerView, _contextInvoker);
		_jointWithSpacePresenter = new JointWithSpacePresenter(_view.JointWithSpaceView, _contextInvoker);
		_jointTypeVPresenter = new JointTypeVPresenter(_view.JointTypeVView, _contextInvoker);
		_jointWithoutSpacePresenter = new JointWithoutSpacePresenter(_view.JointWithoutSpaceView, _contextInvoker);
		_cameraPresenter = new CameraPresenter(_view.CameraView, paramSource.Camera, _contextInvoker);
		_multiPassWeldingType1Presenter = new MultiPassWeldingType1Presenter(_view.MultiPassWeldingType1View, _contextInvoker);
		_multiPassWeldingType2Presenter = new MultiPassWeldingType2Presenter(_view.MultiPassWeldingType2View, _contextInvoker);
		_sensorPresenter = new SensorPresenter(_view.SensorView, _contextInvoker);
		_replayModePresenter = new ReplayModePresenter(_view.ReplayModeView);
		_replayPresenter = new ReplayPresenter(_view.ReplayView, _contextInvoker);
		_weldingHistoryImagePresenter = new WeldingHistoryImagePresenter(_view.WeldingHistoryImageView);
		_motorPCBPresenter = (_activeActionTypes.HasFlag(ActionType.MotorPCB) ? new MotorPCBPresenter(_view.MotorPCBView, _contextInvoker) : null);
		_tcpModbusPresenter = (_activeActionTypes.HasFlag(ActionType.TcpModbus) ? new TcpModbusPresenter(_view.TcpModbusView, _contextInvoker) : null);
		_discreteOutputsPresenter = (_activeActionTypes.HasFlag(ActionType.DiscreteOutput) ? new DiscreteOutputsPresenter(_view.DiscreteOutputsView, _contextInvoker) : null);
		_passwordChangePresenter = new PasswordChangePresenter(() => uiFactory.PasswordChangeView, uiFactory.NotificationProvider, _contextInvoker);
		_passwordPresenter = new PasswordPresenter(() => uiFactory.PasswordView, _passwordChangePresenter, _contextInvoker);
		_paramManagementPresenter = new ParamManagementPresenter(_passwordPresenter, uiFactory.NotificationProvider, _contextInvoker);
		_paramManagementPresenter.AttachView(_view.ParamManagementView);
		_viewBehaviour = currentSettings.MainViewBehaviour;
		SetViewBehaviour(_viewBehaviour);
		_multiPassWeldingType = currentSettings.MultiPassWeldingType;
		_isReplayModeEnabled = currentSettings.ReplayMode;
		_shMemActions = new Dictionary<int, Action>
		{
			{ 19, OnShMemCurrentResult },
			{ 21, OnShMemHistoryImage },
			{ 18, OnShMemCurrentTrackingState },
			{ 5, OnShMemCurrentType },
			{ 1, OnShMemIsSensorDetected },
			{ 25, OnShMemIsReplayMode },
			{ 37, OnShMemCurrentModeRange },
			{ 23, OnShMemIsMultiPassWeldableType },
			{ 24, OnShMemIsMultiPassWeldingEnabled },
			{ 14, OnShMemIsLicensed },
			{ 20, OnShMemCurrentStrategyType },
			{ 38, OnShMemShowDebugGraphics }
		};
		_eventHandlers = new List<Action<object, KeyableObjectChangedEventArgs>>(5)
		{
			_contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(MotorPCBParamChanged),
			_contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(DiscreteOutputsParamChanged),
			_contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(TcpModbusParamChanged),
			_contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(WidthFilterParamChanged),
			_contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(WeldingHistoryParamChanged)
		};
		_motorPCBParam.ParamChanged += _eventHandlers[0].Invoke;
		_discreteOutputsParam.ParamChanged += _eventHandlers[1].Invoke;
		_tcpModbusParam.ParamChanged += _eventHandlers[2].Invoke;
		_widthFilterParam.ParamChanged += _eventHandlers[3].Invoke;
		_weldingHistoryParam.ParamChanged += _eventHandlers[4].Invoke;
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		_view.PropertyChanged += ViewPropertyChanged;
		_view.ViewShown += ViewShown;
		_ignoreView = true;
	}

	private void ViewShown(object sender, EventArgs e)
	{
		Init();
		_view.ViewShown -= ViewShown;
	}

	private void Init()
	{
		if (!_initialized)
		{
			ShMem shMem = Sys.Instance.ShMem;
			Settings currentSettings = Sys.Instance.CurrentSettings;
			_view.SetSupportedProfileTypes(shMem.SupportedProfileTypes);
			_view.SetTrackingState(shMem.CurrentTrackingState);
			UpdateProfileType(shMem.CurrentType);
			UpdateReplayMode(shMem.IsReplayMode);
			UpdateMultiPassWeldingEnabled();
			_view.ShowDebugGraphics = shMem.ShowDebugGraphics;
			_view.SetMotorPCBEnabled(_motorPCBPresenter != null && _motorPCBParam.IsEnabled);
			_view.SetTcpModbusEnabled(_tcpModbusPresenter != null && _tcpModbusParam.IsEnabled);
			_view.SetDiscreteOutputsEnabled(_discreteOutputsPresenter != null && _discreteOutputsParam.IsEnabled);
			_view.DesiredHistoryImageHeight = currentSettings.WeldingHistoryImageHeight;
			_view.SetWeldingHistoryImageEnabled(_weldingHistoryParam.IsEnabled);
			_view.SetIsCameraType(shMem.CurrentStrategyType == StrategyType.Camera);
			_view.OpenSettingsCommand = new SimpleCommand(delegate
			{
				SettingsPresenter.ShowView();
			});
			_view.UserClosingCommand = new SimpleCommand(delegate
			{
				Close(isUserClosing: true);
			});
			_view.ClosingCommand = new SimpleCommand(delegate
			{
				Close(isUserClosing: false);
			});
			_sensorPresenter.ShowTemp = currentSettings.SensorConfig.ReadTemp;
			_sensorPresenter.TempLimit = currentSettings.SensorConfig.TempWarningThreshold;
			if (_tcpModbusPresenter != null)
			{
				_tcpModbusPresenter.SeparateModbusCoordinateLinking = currentSettings.SeparateModbusCoordinateLinking;
			}
			UpdateIsLicensed(shMem.IsLicensed);
			UpdateDebugGraphics(_view.ShowDebugGraphics);
			UpdateTargets();
			UpdateWidthSegments();
			_graphicElementsPresenter.Repaint();
			_graphicElementsPresenter.IsEnabled = true;
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void SetViewBehaviour(MainViewBehaviour behaviour)
	{
		if (behaviour.SetLocation)
		{
			_view.SetCustomLocation(behaviour.Location);
		}
		if (behaviour.SetSize)
		{
			_view.SetCustomSize(behaviour.Size);
		}
		_view.SetAllowResizing(behaviour.AllowResizing);
		_view.SetShowControlButtons(behaviour.ShowControlButtons);
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_ignoreView)
		{
			return;
		}
		string propertyName = e.PropertyName;
		if (!(propertyName == "CurrentProfileType"))
		{
			if (propertyName == "ShowDebugGraphics")
			{
				Sys.Instance.ShMem.ShowDebugGraphics = _view.ShowDebugGraphics;
			}
		}
		else
		{
			Sys.Instance.ShMem.CurrentType = _view.CurrentProfileType;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (!_shMemActions.TryGetValue(e.Key, out var value))
		{
			return;
		}
		if (e.Key == 19)
		{
			Result currentResult_Shared = Sys.Instance.ShMem.GetCurrentResult_Shared();
			if (currentResult_Shared == null)
			{
				return;
			}
			Result result = Interlocked.Exchange(ref _currentResult, currentResult_Shared);
			if (result != null)
			{
				result.SharedDispose();
				return;
			}
		}
		_contextInvoker.RunAction(value);
	}

	private void OnShMemCurrentType()
	{
		UpdateProfileType(Sys.Instance.ShMem.CurrentType);
	}

	private void OnShMemIsMultiPassWeldableType()
	{
		UpdateMultiPassWeldingEnabled();
	}

	private void OnShMemIsMultiPassWeldingEnabled()
	{
		UpdateMultiPassWeldingEnabled();
	}

	private void OnShMemIsLicensed()
	{
		UpdateIsLicensed(Sys.Instance.ShMem.IsLicensed);
	}

	private void OnShMemCurrentResult()
	{
		Result result = Interlocked.Exchange(ref _currentResult, null);
		_graphicElementsPresenter.SetResult(result);
		_graphicElementsPresenter.Repaint();
		_imagePresenter.Result = result;
		_depthAnalyzerPresenter.Result = result;
		_jointTypeVPresenter.Result = result;
		_jointWithoutSpacePresenter.Result = result;
		result.SharedDispose();
	}

	private void OnShMemHistoryImage()
	{
		_weldingHistoryImagePresenter.UpdateImage();
	}

	private void OnShMemIsSensorDetected()
	{
		UpdateTargets();
		_graphicElementsPresenter.Repaint();
	}

	private void OnShMemIsReplayMode()
	{
		UpdateReplayMode(Sys.Instance.ShMem.IsReplayMode);
		UpdateTargets();
		_graphicElementsPresenter.SetResult(null);
		_graphicElementsPresenter.Repaint();
	}

	private void OnShMemCurrentModeRange()
	{
		_graphicElementsPresenter.SetSensorRange(Sys.Instance.ShMem.CurrentModeRange);
		_graphicElementsPresenter.Repaint();
	}

	private void OnShMemCurrentStrategyType()
	{
		_view.SetIsCameraType(Sys.Instance.ShMem.CurrentStrategyType == StrategyType.Camera);
	}

	private void OnShMemCurrentTrackingState()
	{
		_view.SetTrackingState(Sys.Instance.ShMem.CurrentTrackingState);
	}

	private void OnShMemShowDebugGraphics()
	{
		UpdateDebugGraphics(_view.ShowDebugGraphics);
		_graphicElementsPresenter.Repaint();
	}

	private void MotorPCBParamChanged(KeyableObjectChangedEventArgs e)
	{
		if (_motorPCBPresenter != null)
		{
			switch (e.Key)
			{
			case 1:
				_view.SetMotorPCBEnabled(_motorPCBParam.IsEnabled);
				UpdateMotorPCBTarget();
				_graphicElementsPresenter.Repaint();
				break;
			case 128:
			case 256:
				UpdateMotorPCBTarget();
				_graphicElementsPresenter.Repaint();
				break;
			}
		}
	}

	private void TcpModbusParamChanged(KeyableObjectChangedEventArgs e)
	{
		if (_tcpModbusPresenter != null)
		{
			switch (e.Key)
			{
			case 1:
				_view.SetTcpModbusEnabled(_tcpModbusParam.IsEnabled);
				UpdateTcpModbusTarget();
				_graphicElementsPresenter.Repaint();
				break;
			case 4:
			case 8:
				UpdateTcpModbusTarget();
				_graphicElementsPresenter.Repaint();
				break;
			}
		}
	}

	private void DiscreteOutputsParamChanged(KeyableObjectChangedEventArgs e)
	{
		if (_discreteOutputsPresenter != null)
		{
			switch (e.Key)
			{
			case 1:
				_view.SetDiscreteOutputsEnabled(_discreteOutputsParam.IsEnabled);
				UpdateDiscreteOutputTarget();
				_graphicElementsPresenter.Repaint();
				break;
			case 2:
			case 4:
			case 8:
			case 16:
				UpdateDiscreteOutputTarget();
				_graphicElementsPresenter.Repaint();
				break;
			}
		}
	}

	private void WeldingHistoryParamChanged(KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 1)
		{
			bool isEnabled = _weldingHistoryParam.IsEnabled;
			_view.SetWeldingHistoryImageEnabled(isEnabled);
			_weldingHistoryImagePresenter.SetIsEnabled(isEnabled);
		}
	}

	private void WidthFilterParamChanged(KeyableObjectChangedEventArgs e)
	{
		UpdateWidthSegments();
		_graphicElementsPresenter.Repaint();
	}

	private void UpdateProfileType(ProfileType type)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		_view.CurrentProfileType = type;
		_ignoreView = ignoreView;
	}

	private void UpdateReplayMode(bool isReplayMode)
	{
		_view.SetSensorEnabled(!isReplayMode);
		_view.SetReplayEnabled(isReplayMode);
		_view.SetReplayModeEnabled(!isReplayMode && _isReplayModeEnabled);
	}

	private void UpdateMultiPassWeldingEnabled()
	{
		if (Sys.Instance.ShMem.IsMultiPassWeldableType && Sys.Instance.ShMem.IsMultiPassWeldingEnabled)
		{
			_view.SetEnabledMultiPassWeldingType(_multiPassWeldingType);
		}
		else
		{
			_view.SetEnabledMultiPassWeldingType(MultiPassWeldingType.None);
		}
	}

	private void UpdateDebugGraphics(bool isEnabled)
	{
		_graphicElementsPresenter.SetDebug(isEnabled);
	}

	private void UpdateTargets()
	{
		if (_discreteOutputsPresenter != null)
		{
			UpdateDiscreteOutputTarget();
		}
		if (_tcpModbusPresenter != null)
		{
			UpdateTcpModbusTarget();
		}
		if (_motorPCBPresenter != null)
		{
			UpdateMotorPCBTarget();
		}
	}

	private void UpdateDiscreteOutputTarget()
	{
		Vertex2F vectorA;
		Vertex2F vectorB;
		Vertex2F target;
		if (_discreteOutputsParam.IsEnabled && !Sys.Instance.ShMem.IsReplayMode && Sys.Instance.ShMem.IsSensorDetected)
		{
			double windowX = _discreteOutputsParam.WindowX;
			double windowY = _discreteOutputsParam.WindowY;
			LinkedSystemCoordinateConverter converter = _coordinateConverterManager.GetConverter(ExternalSystemType.DiscreteOutput);
			vectorA = (Vertex2F)converter.ExternalToLocalProjection(new Vertex2F3(windowX, windowY, 0.0));
			vectorB = (Vertex2F)converter.ExternalToLocalProjection(new Vertex2F3(windowX, 0.0 - windowY, 0.0));
			target = converter.LocalLink;
		}
		else
		{
			target = (vectorA = (vectorB = Vertex2F.Invalid));
		}
		_graphicElementsPresenter.UpdateDiscreteOutputTarget(target, vectorA, vectorB);
	}

	private void UpdateTcpModbusTarget()
	{
		Vertex2F target;
		Vertex2F vectorX;
		Vertex2F vectorY;
		if (_tcpModbusParam.IsEnabled && !Sys.Instance.ShMem.IsReplayMode && Sys.Instance.ShMem.IsSensorDetected)
		{
			LinkedSystemCoordinateConverter converter = _coordinateConverterManager.GetConverter(ExternalSystemType.TcpModbus);
			target = converter.LocalLink;
			vectorX = (Vertex2F)converter.ExternalToLocalProjection(new Vertex2F3(1.0, 0.0, 0.0));
			vectorY = (Vertex2F)converter.ExternalToLocalProjection(new Vertex2F3(0.0, 1.0, 0.0));
		}
		else
		{
			target = (vectorX = (vectorY = Vertex2F.Invalid));
		}
		_graphicElementsPresenter.UpdateTarget(target, vectorX, vectorY);
	}

	private void UpdateMotorPCBTarget()
	{
		Vertex2F target;
		Vertex2F vectorX;
		Vertex2F vectorY;
		if (_motorPCBParam.IsEnabled && !Sys.Instance.ShMem.IsReplayMode && Sys.Instance.ShMem.IsSensorDetected)
		{
			LinkedSystemCoordinateConverter converter = _coordinateConverterManager.GetConverter(ExternalSystemType.MotorPCB);
			target = converter.LocalLink;
			vectorX = (Vertex2F)converter.ExternalToLocalProjection(new Vertex2F3(1.0, 0.0, 0.0));
			vectorY = (Vertex2F)converter.ExternalToLocalProjection(new Vertex2F3(0.0, 1.0, 0.0));
		}
		else
		{
			target = (vectorX = (vectorY = Vertex2F.Invalid));
		}
		_graphicElementsPresenter.UpdateTarget(target, vectorX, vectorY);
	}

	private void UpdateIsLicensed(bool? isLicensed)
	{
		string text = MessagesSP.Msg.Get(101);
		if ((!isLicensed) ?? false)
		{
			text += MessagesSP.Msg.Get(102);
		}
		_view.SetCaption(text);
	}

	private void UpdateWidthSegments()
	{
		if (_widthFilterParam.IsEnabled)
		{
			_graphicElementsPresenter.SetMinWidthLimit(_widthFilterParam.MinY);
			_graphicElementsPresenter.SetMaxWidthLimit(_widthFilterParam.MaxY);
		}
		else
		{
			_graphicElementsPresenter.SetMinWidthLimit(double.NaN);
			_graphicElementsPresenter.SetMaxWidthLimit(double.NaN);
		}
	}

	public void PreClose()
	{
		_view.PreClose();
	}

	private void Close(bool isUserClosing)
	{
		if (isUserClosing)
		{
			if (!_viewBehaviour.AllowUserClosing)
			{
				return;
			}
			if (_viewBehaviour.ConfirmClosing)
			{
				_uiFactory.NotificationProvider.ShowConfirmation(MessagesSP.Msg.Get(6)).ContinueWith(delegate(Task<bool?> t)
				{
					if (t.Status != TaskStatus.RanToCompletion || !((!t.Result) ?? false))
					{
						Close1();
					}
				}, _uiFactory.Context);
				return;
			}
		}
		Close1();
	}

	private void Close1()
	{
		Sys.Instance.ShMem.IsClosing = true;
	}

	public void Dispose()
	{
		if (_settingsPresenter != null)
		{
			_settingsPresenter.Dispose();
			_settingsPresenter = null;
		}
		_sensorPresenter.Dispose();
		_replayModePresenter.Dispose();
		_replayPresenter.Dispose();
		_weldingHistoryImagePresenter.Dispose();
		_motorPCBPresenter?.Dispose();
		_tcpModbusPresenter?.Dispose();
		_discreteOutputsPresenter?.Dispose();
		_depthAnalyzerPresenter.Dispose();
		_jointWithSpacePresenter.Dispose();
		_jointTypeVPresenter.Dispose();
		_jointWithoutSpacePresenter.Dispose();
		_multiPassWeldingType1Presenter.Dispose();
		_cameraPresenter.Dispose();
		_passwordChangePresenter.Dispose();
		_passwordPresenter.Dispose();
		_paramManagementPresenter.Dispose();
		_motorPCBParam.ParamChanged -= _eventHandlers[0].Invoke;
		_discreteOutputsParam.ParamChanged -= _eventHandlers[1].Invoke;
		_tcpModbusParam.ParamChanged -= _eventHandlers[2].Invoke;
		_widthFilterParam.ParamChanged -= _eventHandlers[3].Invoke;
		_weldingHistoryParam.ParamChanged -= _eventHandlers[4].Invoke;
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_view.PropertyChanged -= ViewPropertyChanged;
		_view.ViewShown -= ViewShown;
		_view.OpenSettingsCommand = null;
		_view.UserClosingCommand = null;
		_view.ClosingCommand = null;
	}
}
