using System;
using System.IO;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class FileReadingStrategy : IReadingStrategy, IDisposable
{
	private const int TimerResolution = 5;

	private static readonly IEndianConverter _conv = EndianConverter.LittleEndianConverter;

	private readonly ISysTimerResolution _sysTimerResolution;

	private readonly ReplayModeManager _replayModeManager;

	private readonly SingleThreadTaskScheduler _processingContext;

	private readonly ShMem _shMem;

	private readonly object _locker = new object();

	private readonly FileProcessingStrategy _processingStrategy;

	private readonly WeldingHistoryImageManager _imageManager;

	private readonly ParamSource _param;

	private readonly ProfileRecordingParamDecoder _paramDecoder;

	private string _targetFile;

	private string _nextTargetFile;

	private bool _isEnabled;

	private bool _isRunning;

	private Task _readingTask;

	private bool _isDisposed;

	public StrategyType StrategyType => StrategyType.File;

	public bool IsEnabled
	{
		set
		{
			lock (_locker)
			{
				_isEnabled = value;
			}
		}
	}

	public bool IsReading
	{
		set
		{
			lock (_locker)
			{
				if (_isEnabled && _isRunning && !_isDisposed)
				{
					if (value)
					{
						_replayModeManager.Unpause();
					}
					else
					{
						StopReading();
					}
				}
			}
		}
	}

	public FileReadingStrategy(FileProcessingStrategy processingStrategy, WeldingHistoryImageManager imageManager, ISysTimerResolution sysTimerResolution)
	{
		if (processingStrategy == null || imageManager == null || sysTimerResolution == null)
		{
			throw new ArgumentNullException();
		}
		_processingStrategy = processingStrategy;
		_imageManager = imageManager;
		_sysTimerResolution = sysTimerResolution;
		_param = new ParamSource();
		_paramDecoder = new ProfileRecordingParamDecoder(_conv);
		_replayModeManager = new ReplayModeManager(_imageManager, _processingStrategy, Sys.Instance.ParamSource.WeldingHistory);
		_processingContext = new SingleThreadTaskScheduler();
		_shMem = Sys.Instance.ShMem;
	}

	public void SetTargetFile(string file)
	{
		if (file == null)
		{
			throw new ArgumentNullException();
		}
		Task task;
		lock (_locker)
		{
			if (!_isEnabled || _isDisposed)
			{
				return;
			}
			if (_isRunning)
			{
				StopReading();
				_nextTargetFile = file;
				return;
			}
			_targetFile = file;
			_nextTargetFile = null;
			task = StartReading();
		}
		task.Start(_processingContext);
	}

	private Task StartReading()
	{
		_isRunning = true;
		_replayModeManager.IsStartEnabled = true;
		Task task = new Task(ProcessFile, _targetFile);
		_readingTask = task.ContinueWith(delegate
		{
			_shMem.CurrentReplayFile = null;
			_shMem.TotalReplayPeriod = null;
			_shMem.CurrentReplayPosition = null;
			Task task2;
			lock (_locker)
			{
				_isRunning = false;
				_readingTask = null;
				string nextTargetFile = _nextTargetFile;
				_nextTargetFile = null;
				if (!_isEnabled || _isDisposed || nextTargetFile == null)
				{
					return;
				}
				_targetFile = nextTargetFile;
				task2 = StartReading();
			}
			task2.Start(_processingContext);
		}, TaskContinuationOptions.ExecuteSynchronously);
		return task;
	}

	private void ProcessFile(object obj)
	{
		string text = (string)obj;
		try
		{
			using ProfileRecordStore profileRecordStore = new ProfileRecordStore(text, _paramDecoder, _param, _conv);
			if (profileRecordStore.Init())
			{
				RecordingHeader header = profileRecordStore.Header;
				LocalCoordinateConverter localCoordinateConverter = new LocalCoordinateConverter(header.LocalCoordinateConfig);
				ExternalCoordinateConverter externalCoordinateConverter = new ExternalCoordinateConverter(header.ExternalCoordinateConfig);
				CoordinateConverterManager coordinateConverterManager = new CoordinateConverterManager(localCoordinateConverter, externalCoordinateConverter);
				_processingStrategy.UpdateParam(header.GetSensorRange(), profileRecordStore.RootParamKey, coordinateConverterManager, header.MultiPassWeldingType);
				_shMem.CurrentReplayFile = Path.GetFileName(text);
				_shMem.TotalReplayPeriod = profileRecordStore.TotalPeriod;
				_replayModeManager.StartPlayingLoop(profileRecordStore);
			}
		}
		catch (Exception ex) when (ex is RecordFormatException || ex is IOException || ex is ArgumentException || ex is NotSupportedException || ex is SecurityException || ex is UnauthorizedAccessException || ex is ObjectDisposedException || ex is OverflowException)
		{
			MessagesSP.Msg.TraceError(209, text, ex.Message);
		}
	}

	private void StopReading()
	{
		_replayModeManager.IsStartEnabled = false;
		_replayModeManager.Stop();
	}

	public Task Load(CancellationToken cToken)
	{
		lock (_locker)
		{
			if (_isDisposed)
			{
				return Task.CompletedTask;
			}
			if (_isRunning)
			{
				throw new InvalidOperationException();
			}
		}
		_sysTimerResolution.Set(5);
		return Task.Factory.StartNew(delegate
		{
			Sys.Instance.ParamSource.ProfileRecording.IsEnabled = false;
			_processingStrategy.SaveState();
			_shMem.ReplayModeRange = null;
			_shMem.CurrentReplayPosition = null;
			_shMem.TotalReplayPeriod = null;
			_shMem.IsReplayMode = true;
			Sys.Instance.ParamSource.WeldingHistory.IsEnabled = true;
		}, CancellationToken.None, TaskCreationOptions.None, _processingContext);
	}

	public Task Unload()
	{
		Task task;
		lock (_locker)
		{
			if (_isDisposed)
			{
				return Task.CompletedTask;
			}
			if (_isRunning)
			{
				StopReading();
				task = _readingTask;
			}
			else
			{
				task = Task.CompletedTask;
			}
		}
		return task.ContinueWith(delegate
		{
			_shMem.IsReplayMode = false;
			_processingStrategy.RestoreState();
			_sysTimerResolution.Restore();
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, _processingContext);
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (_isDisposed)
			{
				return;
			}
			_isDisposed = true;
		}
		StopReading();
		_replayModeManager.Dispose();
		_paramDecoder.Dispose();
		_processingContext.Dispose();
	}
}
