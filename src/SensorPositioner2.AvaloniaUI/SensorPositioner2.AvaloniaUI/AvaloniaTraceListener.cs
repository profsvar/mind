using System;
using System.Diagnostics;
using System.Globalization;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class AvaloniaTraceListener : TraceListener
{
	private const int DefaultCapacity = 16384;

	private static readonly string OverflowIndication = "{...}" + Environment.NewLine;

	private static readonly string MessageFormat = "{0,0:T}: {1}";

	private static readonly string MessageFormatNewLine = "{0,0:T}: {1}" + Environment.NewLine;

	private readonly object _locker = new object();

	private readonly string[] _traces;

	private int _count;

	private int _prevCount;

	private bool _isDisposed;

	public AvaloniaTraceListener()
	{
		Name = "AvaloniaTraceListener";
		_traces = new string[16384];
	}

	public string[] GetAndClearAccumulatedTraces()
	{
		lock (_locker)
		{
			if (_count == 0 || _isDisposed)
			{
				return null;
			}
			string[] array = new string[_count];
			Array.Copy(_traces, array, _count);
			ArrayHelper.SetValue(_traces, _count, checked(_prevCount - _count), null);
			_prevCount = _count;
			_count = 0;
			return array;
		}
	}

	public override void Write(string message)
	{
		Write(message, breakLine: false);
	}

	public override void WriteLine(string message)
	{
		Write(message, breakLine: true);
	}

	private void Write(string message, bool breakLine)
	{
		string format = (breakLine ? MessageFormatNewLine : MessageFormat);
		checked
		{
			lock (_locker)
			{
				if (!_isDisposed)
				{
					if (_count == 16384)
					{
						_traces[_count - 1] = OverflowIndication;
						return;
					}
					_traces[_count] = string.Format(CultureInfo.InvariantCulture, format, DateTime.Now, message);
					_count++;
				}
			}
		}
	}

	public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
	{
		if (base.Filter == null || base.Filter.ShouldTrace(eventCache, source, eventType, id, null, null, data, null))
		{
			string message = data?.ToString() ?? string.Empty;
			WriteLine(message);
		}
	}

	public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
	{
		if (base.Filter == null || base.Filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, data))
		{
			WriteLine((data != null) ? string.Join(", ", data) : string.Empty);
		}
	}

	public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
	{
		if (base.Filter == null || base.Filter.ShouldTrace(eventCache, source, eventType, id, message, null, null, null))
		{
			WriteLine(message);
		}
	}

	public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
	{
		if (base.Filter == null || base.Filter.ShouldTrace(eventCache, source, eventType, id, format, args, null, null))
		{
			if (args != null)
			{
				WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
			}
			else
			{
				WriteLine(format);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			lock (_locker)
			{
				_isDisposed = true;
			}
		}
		base.Dispose(disposing);
	}
}
