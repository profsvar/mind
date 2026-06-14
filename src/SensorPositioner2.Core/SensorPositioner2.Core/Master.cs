using System;
using System.Threading;
using System.Threading.Tasks;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

public sealed class Master
{
	private readonly ShMem _shMem;

	private readonly UIFactory _uiFactory;

	private readonly SuperManager _superManager;

	private readonly GpioManager _gpioManager;

	private readonly WeldingHistoryImageManager _imageManager;

	private readonly SensorParamManager _sensorParamManager;

	private readonly ReadingContext _readingContext;

	private readonly ExternalSystemContext _externalSystemContext;

	private readonly CoordinateConverterManager _coordinateConverterManager;

	private readonly ProcessingStateManager _processingStateManager;

	private readonly ActionManager _actionManager;

	private readonly MultiPassWeldingManager _multiPassWeldingManager;

	private readonly SensorTempMonitor _sensorTempMonitor;

	private readonly ParamObserver _paramObserver;

	private readonly IReadingStrategy _dummyReadingStrategy;

	private readonly Lazy<FileReadingStrategy> _fileReadingStrategy;

	private readonly int _profileReadInterval;

	private readonly object _locker = new object();

	private MainPresenter _mainPresenter;

	private IReadingStrategy _sensorReadingStrategy;

	private IReadingStrategy _sensorFlowReadingStrategy;

	private IReadingStrategy _cameraReadingStrategy;

	public Master(UIFactory uiFactory, IMessageLoadable messages)
	{
		if (uiFactory == null || messages == null)
		{
			throw new ArgumentNullException();
		}
		_shMem = Sys.Instance.ShMem;
		_uiFactory = uiFactory;
		messages.Load(new UIMessages());
		MessagesSP.Msg.TraceInformation(100, "2.5.1");
		Settings currentSettings = Sys.Instance.CurrentSettings;
		SensorConfig sensorConfig = currentSettings.SensorConfig;
		_profileReadInterval = currentSettings.ProfileReadInterval;
		ActionType activeActionTypes = currentSettings.ActiveActionTypes | (ActionType)(-1024);
		_superManager = new SuperManager(sensorConfig);
		_gpioManager = (currentSettings.GpioConfig.IsEnabled ? new GpioManager(currentSettings.GpioConfig.Configuration) : null);
		_imageManager = new WeldingHistoryImageManager();
		_sensorParamManager = new SensorParamManager(_superManager);
		_readingContext = new ReadingContext();
		_externalSystemContext = new ExternalSystemContext();
		_processingStateManager = new ProcessingStateManager(currentSettings.MultiPassWeldingType);
		_actionManager = new ActionManager(activeActionTypes, _superManager, _imageManager, _externalSystemContext);
		_multiPassWeldingManager = new MultiPassWeldingManager(currentSettings.MultiPassWeldingType);
		_sensorTempMonitor = (sensorConfig.ReadTemp ? new SensorTempMonitor(_superManager, sensorConfig.TempUpdateInterval) : null);
		_paramObserver = new ParamObserver();
		_dummyReadingStrategy = new DummyReadingStrategy();
		_sensorReadingStrategy = _dummyReadingStrategy;
		_cameraReadingStrategy = _dummyReadingStrategy;
		_sensorFlowReadingStrategy = _dummyReadingStrategy;
		_fileReadingStrategy = new Lazy<FileReadingStrategy>(FileReadingStrategyFactoryMethod);
		LocalCoordinateConverter localCoordinateConverter = new LocalCoordinateConverter(sensorConfig.LocalCoordinateConfig);
		ExternalCoordinateConverter externalCoordinateConverter = new ExternalCoordinateConverter(currentSettings.ExternalCoordinateConfig);
		_coordinateConverterManager = new CoordinateConverterManager(localCoordinateConverter, externalCoordinateConverter);
		_shMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		UpdateReadingStrategy();
	}

	private FileReadingStrategy FileReadingStrategyFactoryMethod()
	{
		return new FileReadingStrategy(new FileProcessingStrategy(), _imageManager, Sys.Instance.SysTimerResolution);
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 4:
			UpdateIsReading();
			break;
		case 1:
			if (_shMem.IsSensorDetected)
			{
				OnSensorDetected();
			}
			break;
		case 5:
		case 26:
			UpdateReadingStrategy();
			break;
		case 27:
			_fileReadingStrategy.Value.IsReading = true;
			break;
		case 28:
			_fileReadingStrategy.Value.IsReading = false;
			break;
		case 33:
			_fileReadingStrategy.Value.SetTargetFile(_shMem.ReplayTargetFile);
			break;
		case 39:
			if (_shMem.IsClosing)
			{
				Close();
			}
			break;
		}
	}

	public void Run()
	{
		if (!Sys.Instance.SettingsLoaded)
		{
			_uiFactory.NotificationProvider.ShowError(MessagesSP.Msg.Get(4));
		}
		if (!Sys.Instance.ParamsLoaded)
		{
			_uiFactory.NotificationProvider.ShowError(MessagesSP.Msg.Get(200));
		}
		_mainPresenter = new MainPresenter(_uiFactory, _coordinateConverterManager);
		_actionManager.Init();
		_gpioManager?.Init();
		Sys.Instance.ShutdownSignaled += OnShutdownSignaled;
		_superManager.DetectSensor().ContinueWith(delegate(Task<bool> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result)
			{
				_shMem.IsSensorDetected = true;
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void OnSensorDetected()
	{
		SensorRange sensorRange = _shMem.SensorRange;
		double pixelSize = Sys.Instance.CurrentSettings.SensorConfig.PixelSize;
		_paramObserver.SetSensorRange(sensorRange.Distance, sensorRange.FarWidth);
		SensorProcessingStrategy processingStrategy = new SensorProcessingStrategy(sensorRange, _multiPassWeldingManager.Type, _actionManager, _externalSystemContext, _coordinateConverterManager, _processingStateManager);
		CameraProcessingStrategy processingStrategy2 = new CameraProcessingStrategy(sensorRange, pixelSize, _actionManager, _externalSystemContext, _coordinateConverterManager, _processingStateManager);
		lock (_locker)
		{
			_sensorFlowReadingStrategy = new SensorFlowReadingStrategy(_superManager, _sensorParamManager, processingStrategy);
			_cameraReadingStrategy = new CameraReadingStrategy2(_superManager, _sensorParamManager, processingStrategy2);
			UpdateReadingStrategy();
			UpdateIsReading();
		}
		_sensorTempMonitor?.Start();
	}

	private void UpdateReadingStrategy()
	{
		lock (_locker)
		{
			bool isReplayModeRequested = _shMem.IsReplayModeRequested;
			IReadingStrategy strategy;
			if (_shMem.CurrentType == ProfileType.JointWithoutSpace)
			{
				IReadingStrategy readingStrategy;
				if (!isReplayModeRequested)
				{
					readingStrategy = _cameraReadingStrategy;
				}
				else
				{
					IReadingStrategy value = _fileReadingStrategy.Value;
					readingStrategy = value;
				}
				strategy = readingStrategy;
			}
			else
			{
				IReadingStrategy readingStrategy2;
				if (!isReplayModeRequested)
				{
					readingStrategy2 = _sensorFlowReadingStrategy;
				}
				else
				{
					IReadingStrategy value = _fileReadingStrategy.Value;
					readingStrategy2 = value;
				}
				strategy = readingStrategy2;
			}
			_readingContext.UpdateStrategy(strategy);
		}
	}

	private void UpdateIsReading()
	{
		lock (_locker)
		{
			bool isReading = _shMem.IsReading;
			_sensorReadingStrategy.IsReading = isReading;
			_sensorFlowReadingStrategy.IsReading = isReading;
			_cameraReadingStrategy.IsReading = isReading;
		}
	}

	private bool UpdateSettings()
	{
		Settings currentSettings = Sys.Instance.CurrentSettings;
		currentSettings.LastProfileType = _shMem.CurrentType;
		currentSettings.ShowDebugGraphics = _shMem.ShowDebugGraphics;
		currentSettings.WeldingHistoryImageHeight = _uiFactory.MainView.DesiredHistoryImageHeight;
		return Sys.Instance.SaveSettings();
	}

	private void Close()
	{
		Task.Factory.StartNew(delegate
		{
			Close1();
		}, CancellationToken.None, TaskCreationOptions.None, _uiFactory.Context);
	}

	private void Close1()
	{
		if (!UpdateSettings())
		{
			_uiFactory.NotificationProvider.ShowError(MessagesSP.Msg.Get(5)).ContinueWith(delegate
			{
				Close2();
			}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, _uiFactory.Context);
		}
		else
		{
			Close2();
		}
	}

	private void Close2()
	{
		if (!Sys.Instance.ParamsLoaded)
		{
			Sys.Instance.SaveParams(allowOverwrite: false);
		}
		if (_mainPresenter != null)
		{
			_mainPresenter.PreClose();
			_mainPresenter.Dispose();
		}
		_gpioManager?.Dispose();
		_sensorTempMonitor?.Dispose();
		_readingContext.Close().ContinueWith(delegate
		{
			Close3();
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void Close3()
	{
		if (_fileReadingStrategy.IsValueCreated)
		{
			_fileReadingStrategy.Value.Dispose();
		}
		_sensorParamManager.Dispose();
		_multiPassWeldingManager.Dispose();
		_paramObserver.Dispose();
		_imageManager.Dispose();
		_shMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_actionManager.Close().ContinueWith(delegate
		{
			Close4();
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, _uiFactory.Context);
	}

	private void Close4()
	{
		_superManager.Dispose();
		_shMem.SetCloseStateFlag(CloseState.User);
		_uiFactory.MainView.DoClose();
	}

	private void OnShutdownSignaled(object sender, EventArgs e)
	{
		_actionManager.Close();
		UpdateSettings();
	}
}
