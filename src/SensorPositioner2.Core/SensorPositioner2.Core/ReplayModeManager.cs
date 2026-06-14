using System;
using System.Threading;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class ReplayModeManager : IDisposable
{
	private sealed class State
	{
		private bool _isStartIndexSet;

		private bool _isEnabled;

		private int _lastStartIndex;

		private int _imageWidth;

		public bool IsWidthChanged { get; private set; }

		public bool IsEnabledChanged { get; private set; }

		public bool IsPositionSet { get; private set; }

		public int CurrentIndex { get; private set; }

		public int CurrentStartIndex { get; private set; }

		public int ProfileCount { get; private set; }

		public bool IsStartIndexChanged => CurrentStartIndex != _lastStartIndex;

		private bool IsUpdated
		{
			get
			{
				if (!IsPositionSet)
				{
					return _isStartIndexSet;
				}
				return true;
			}
		}

		public bool HasEnded => CurrentIndex == ProfileCount;

		public int ImageWidth
		{
			get
			{
				return _imageWidth;
			}
			set
			{
				if (_imageWidth != value)
				{
					_imageWidth = value;
					IsWidthChanged = true;
				}
			}
		}

		public bool IsEnabled
		{
			get
			{
				return _isEnabled;
			}
			set
			{
				if (_isEnabled != value)
				{
					_isEnabled = value;
					IsEnabledChanged = true;
				}
			}
		}

		public void Reset(int profileCount, int width)
		{
			ProfileCount = profileCount;
			ImageWidth = width;
			CurrentIndex = 0;
			CurrentStartIndex = 0;
			ResetUpdate();
		}

		private State Clone()
		{
			return new State
			{
				_isStartIndexSet = _isStartIndexSet,
				_lastStartIndex = _lastStartIndex,
				_imageWidth = _imageWidth,
				_isEnabled = _isEnabled,
				IsPositionSet = IsPositionSet,
				IsWidthChanged = IsWidthChanged,
				CurrentIndex = CurrentIndex,
				CurrentStartIndex = CurrentStartIndex,
				ProfileCount = ProfileCount,
				IsEnabledChanged = IsEnabledChanged
			};
		}

		public bool Forward()
		{
			if (IsUpdated)
			{
				return false;
			}
			_lastStartIndex = CurrentStartIndex;
			checked
			{
				CurrentStartIndex += ImageWidth;
				_isStartIndexSet = true;
				return true;
			}
		}

		public bool Backward()
		{
			if (IsUpdated)
			{
				return false;
			}
			_lastStartIndex = CurrentStartIndex;
			checked
			{
				CurrentStartIndex -= ImageWidth;
				_isStartIndexSet = true;
				return true;
			}
		}

		public bool SetPosition(int val)
		{
			if (IsUpdated || val < 0 || val >= ImageWidth)
			{
				return false;
			}
			checked
			{
				int val2 = CurrentStartIndex + val;
				CurrentIndex = Math.Max(0, Math.Min(val2, ProfileCount - 1));
				IsPositionSet = true;
				return true;
			}
		}

		public State CompleteUpdate()
		{
			checked
			{
				int val = ((!IsPositionSet) ? CurrentStartIndex : (CurrentIndex - (ImageWidth >> 1)));
				CurrentStartIndex = Math.Max(0, Math.Min(val, ProfileCount - ImageWidth));
				State result = Clone();
				ResetUpdate();
				return result;
			}
		}

		private void ResetUpdate()
		{
			IsPositionSet = (_isStartIndexSet = false);
			bool isWidthChanged = (IsEnabledChanged = false);
			IsWidthChanged = isWidthChanged;
			_lastStartIndex = CurrentStartIndex;
		}

		public void IncCurrentIndex()
		{
			checked
			{
				if (CurrentIndex < ProfileCount)
				{
					bool num = CurrentIndex >= CurrentStartIndex && CurrentIndex < CurrentStartIndex + ImageWidth;
					CurrentIndex++;
					if (num && CurrentIndex == CurrentStartIndex + ImageWidth)
					{
						Forward();
					}
				}
			}
		}
	}

	private const int DefaultWaitInterval = 50;

	private readonly WeldingHistoryImageManager _imageManager;

	private readonly WeldingHistoryParam _param;

	private readonly FileProcessingStrategy _processingStrategy;

	private readonly ManualResetEvent _eventMRE;

	private readonly object _locker = new object();

	private readonly State _state;

	private bool _isStartEnabled;

	private bool _isPaused;

	private bool _breakRequested;

	private bool _isDisposed;

	public bool IsStartEnabled
	{
		get
		{
			lock (_locker)
			{
				return _isStartEnabled;
			}
		}
		set
		{
			lock (_locker)
			{
				_isStartEnabled = value;
			}
		}
	}

	public ReplayModeManager(WeldingHistoryImageManager imageManager, FileProcessingStrategy processingStrategy, WeldingHistoryParam param)
	{
		if (imageManager == null || processingStrategy == null || param == null)
		{
			throw new ArgumentNullException();
		}
		_imageManager = imageManager;
		_processingStrategy = processingStrategy;
		_param = param;
		_eventMRE = new ManualResetEvent(initialState: false);
		_state = new State();
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 29:
			Pause();
			break;
		case 31:
			Backward();
			break;
		case 30:
			Forward();
			break;
		case 32:
			SetPosition(Sys.Instance.ShMem.ReplayPosition);
			break;
		}
	}

	public void Stop()
	{
		lock (_locker)
		{
			if (!_isDisposed)
			{
				_breakRequested = true;
				_eventMRE.Set();
			}
		}
	}

	public void Unpause()
	{
		lock (_locker)
		{
			if (!_isDisposed && _isPaused)
			{
				_isPaused = false;
				_eventMRE.Set();
			}
		}
	}

	private void Pause()
	{
		lock (_locker)
		{
			if (!_isDisposed)
			{
				_isPaused = !_isPaused;
				_eventMRE.Set();
			}
		}
	}

	private void Forward()
	{
		lock (_locker)
		{
			if (!_isDisposed && _state.Forward())
			{
				_eventMRE.Set();
			}
		}
	}

	private void Backward()
	{
		lock (_locker)
		{
			if (!_isDisposed && _state.Backward())
			{
				_eventMRE.Set();
			}
		}
	}

	private void SetPosition(int val)
	{
		lock (_locker)
		{
			if (!_isDisposed && _state.SetPosition(val))
			{
				_eventMRE.Set();
			}
		}
	}

	public void StartPlayingLoop(ProfileRecordStore store, bool startPaused = true)
	{
		if (store == null)
		{
			throw new ArgumentNullException();
		}
		lock (_locker)
		{
			if (_isDisposed || !_isStartEnabled || store.ProfileCount == 0)
			{
				return;
			}
			_state.Reset(store.ProfileCount.Value, 0);
			_eventMRE.Reset();
			_isPaused = startPaused;
			_breakRequested = false;
		}
		ProfileRecordStore.Data data = null;
		TimeSpan? timeSpan = null;
		TimeSpan timeSpan2 = default(TimeSpan);
		bool? flag = true;
		bool flag2 = true;
		int selectedIdx = -1;
		while (true)
		{
			Vertex historyImageSize = Sys.Instance.ShMem.HistoryImageSize;
			bool isEnabled = _param.IsEnabled;
			bool flag3 = false;
			State state;
			lock (_locker)
			{
				if (_breakRequested)
				{
					break;
				}
				_state.ImageWidth = historyImageSize.X;
				_state.IsEnabled = isEnabled;
				state = _state.CompleteUpdate();
				if (state.HasEnded)
				{
					_isPaused = true;
				}
				if (state.IsPositionSet || (!_isPaused && !flag.HasValue) || flag2)
				{
					flag = true;
					timeSpan = null;
					flag3 = true;
				}
				else if (_isPaused)
				{
					flag = null;
				}
				_eventMRE.Reset();
			}
			flag2 = false;
			bool flag4 = state.IsWidthChanged || state.IsStartIndexChanged || state.IsEnabledChanged;
			bool flag5 = _imageManager.SetParam(state.IsEnabled, historyImageSize.Y, historyImageSize.X, _param.HeightArea, _param.DepthArea, !flag4);
			if (flag4)
			{
				FillImage(store, state.CurrentStartIndex);
			}
			if ((flag4 || flag5) && !flag3)
			{
				UpdateImage(selectedIdx, state.CurrentStartIndex);
			}
			if (flag == true)
			{
				lock (_locker)
				{
					_state.IncCurrentIndex();
				}
				if (!store.GetProfileData(state.CurrentIndex, profileOnly: false, out data))
				{
					if ((flag4 || flag5) && flag3)
					{
						UpdateImage(selectedIdx, state.CurrentStartIndex);
					}
					continue;
				}
			}
			int num;
			if (flag.HasValue)
			{
				TimeSpan timestamp = Sys.Instance.LocalSystemContext.Timestamp;
				TimeSpan localTimestamp = data.ProcessingState.LocalTimestamp;
				if (!timeSpan.HasValue)
				{
					timeSpan = timestamp;
					timeSpan2 = localTimestamp;
					num = 0;
				}
				else
				{
					localTimestamp -= timeSpan2;
					timestamp -= timeSpan.Value;
					num = checked((int)Math.Round((localTimestamp - timestamp).TotalMilliseconds));
					if (localTimestamp.Ticks < 0 || timestamp.Ticks < 0 || (flag == true && num < 0))
					{
						continue;
					}
					if (num > 50)
					{
						num = 50;
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			else
			{
				num = 50;
			}
			if (num > 0 && _eventMRE.WaitOne(num) && flag == true)
			{
				flag = false;
			}
			if (flag == true)
			{
				_processingStrategy.Process(data.Profile, data.Param, data.ProcessingState, data.ExternalSystemState, data.DefaultPoint);
				selectedIdx = state.CurrentIndex;
				UpdateImage(selectedIdx, state.CurrentStartIndex);
				Sys.Instance.ShMem.CurrentReplayPosition = data.Position;
			}
		}
	}

	private void UpdateImage(int selectedIdx, int startIdx)
	{
		_imageManager.SetSelected(checked(selectedIdx - startIdx));
		_imageManager.UpdateImage();
	}

	private void FillImage(ProfileRecordStore store, int idx)
	{
		bool flag = false;
		bool flag2 = false;
		_imageManager.SetText(null);
		_imageManager.BeginFillProfiles();
		while (idx < store.ProfileCount)
		{
			if (store.GetProfileData(idx, profileOnly: true, out var data))
			{
				bool setCenter = false;
				if (!flag2 && data.DefaultPoint.IsValid)
				{
					flag2 = true;
					setCenter = true;
				}
				if (_imageManager.NextFillProfile(data.Profile.Points, data.DefaultPoint, setCenter))
				{
					return;
				}
			}
			else
			{
				if (_imageManager.NextFillProfile(null, Vertex2F.Invalid))
				{
					return;
				}
				data = null;
			}
			idx = checked(idx + 1);
			if (!flag)
			{
				flag = true;
				TimeSpan? val = data?.Position;
				_imageManager.SetText(Converters.TimespanToString(val));
			}
		}
		while (!_imageManager.NextFillProfile(null, Vertex2F.Invalid))
		{
		}
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (!_isDisposed)
			{
				_isDisposed = true;
				Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
				_eventMRE.Dispose();
			}
		}
	}
}
