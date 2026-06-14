using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class TraceVM : BaseVM, IDisposable
{
	private const int TimerInterval = 250;

	private const int DefaultCapacity = 16384;

	private readonly AvaloniaTraceListener _traceListener;

	private readonly string[] _traces;

	private readonly TaskScheduler _context;

	private readonly List<SourceLevels> _supportedSourceLevels;

	private Timer _timer;

	private SourceLevels _currentSourceLevel;

	private int _lastRemovedTraces;

	private int _lastAppendedTraces;

	private int _index;

	private bool _isFull;

	public IEnumerable<SourceLevels> SupportedSourceLevels => _supportedSourceLevels;

	public SourceLevels CurrentSourceLevel
	{
		get
		{
			return _currentSourceLevel;
		}
		set
		{
			if (_supportedSourceLevels.Contains(value))
			{
				if (_currentSourceLevel != value)
				{
					_currentSourceLevel = value;
					_traceListener.Filter = new EventTypeFilter(value);
					NotifyPropertyChanged("CurrentSourceLevel");
				}
			}
			else
			{
				CurrentSourceLevel = _supportedSourceLevels[0];
			}
		}
	}

	public event EventHandler TraceUpdated;

	public TraceVM()
	{
		_supportedSourceLevels = new List<SourceLevels>
		{
			SourceLevels.Off,
			SourceLevels.Error,
			SourceLevels.Warning,
			SourceLevels.Information,
			SourceLevels.Verbose,
			SourceLevels.All
		};
		_context = TaskScheduler.FromCurrentSynchronizationContext();
		_traces = new string[16384];
		_currentSourceLevel = SourceLevels.Information;
		_traceListener = new AvaloniaTraceListener
		{
			Filter = new EventTypeFilter(_currentSourceLevel)
		};
		Tracer.AddListener(_traceListener);
		_timer = new Timer(TimerElapsed, null, 250, -1);
	}

	private void TimerElapsed(object state)
	{
		string[] andClearAccumulatedTraces = _traceListener.GetAndClearAccumulatedTraces();
		Task.Factory.StartNew(delegate(object o)
		{
			string[] array = (string[])o;
			if (array != null)
			{
				AppendTraces(array);
			}
			if (_timer != null)
			{
				_timer.Change(250, -1);
			}
		}, andClearAccumulatedTraces, CancellationToken.None, TaskCreationOptions.None, _context);
	}

	private void AppendTraces(string[] traces)
	{
		int num = 0;
		int num2 = Math.Min(traces.Length, 16384);
		checked
		{
			int num3 = traces.Length - num2;
			int num4 = Math.Min(num2, 16384 - _index);
			if (_isFull)
			{
				num = num4;
			}
			Array.Copy(traces, num3, _traces, _index, num4);
			_index += num4;
			if (_index == 16384)
			{
				int num5 = num2 - num4;
				num += num5;
				Array.Copy(traces, num3 + num4, _traces, 0, num5);
				_index = num5;
				_isFull = true;
			}
			_lastAppendedTraces = num2;
			_lastRemovedTraces = num;
			NotifyTraceUpdated();
		}
	}

	public IEnumerable<string> GetTraces(int from, int count)
	{
		int num = (_isFull ? 16384 : _index);
		if (count <= 0 || from >= num)
		{
			return Enumerable.Empty<string>();
		}
		checked
		{
			if (from < 0)
			{
				count += from;
				from = 0;
				if (count <= 0 || num == 0)
				{
					return Enumerable.Empty<string>();
				}
			}
			count = Math.Min(count, num - from);
		}
		if (_isFull)
		{
			from = checked(_index + from) % 16384;
		}
		checked
		{
			if (from + count <= 16384)
			{
				return Enumerable.Take(Enumerable.Skip(_traces, from), count);
			}
			return Enumerable.Concat(Enumerable.Skip(_traces, from), Enumerable.Take(_traces, count - 16384 + from));
		}
	}

	public IEnumerable<string> GetTrailingTraces(int count)
	{
		int from = checked(_isFull ? (16384 - count) : (_index - count));
		return GetTraces(from, count);
	}

	public void GetLastUpdateInfo(out int removed, out int appended)
	{
		removed = _lastRemovedTraces;
		appended = _lastAppendedTraces;
	}

	public void ClearText()
	{
		_lastRemovedTraces = (_isFull ? 16384 : _index);
		_lastAppendedTraces = 0;
		ArrayHelper.SetValue(_traces, 0, _isFull ? 16384 : _index, null);
		_isFull = false;
		_index = 0;
		NotifyTraceUpdated();
	}

	public void Dispose()
	{
		Tracer.RemoveListener(_traceListener);
		_traceListener.Dispose();
		if (_timer != null)
		{
			_timer.Change(-1, -1);
			_timer.Dispose();
			_timer = null;
		}
	}

	private void NotifyTraceUpdated()
	{
		this.TraceUpdated?.Invoke(this, EventArgs.Empty);
	}
}
