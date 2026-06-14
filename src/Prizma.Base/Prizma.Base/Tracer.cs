using System.Diagnostics;
using System.Threading;

namespace Prizma.Base;

public static class Tracer
{
	public static readonly TraceSource Tr;

	private static int _traceHighFreq;

	public static bool TraceHighFreq
	{
		get
		{
			return Interlocked.CompareExchange(ref _traceHighFreq, 1, 1) == 1;
		}
		set
		{
			if (value)
			{
				Interlocked.CompareExchange(ref _traceHighFreq, 1, 0);
			}
			else
			{
				Interlocked.CompareExchange(ref _traceHighFreq, 0, 1);
			}
		}
	}

	static Tracer()
	{
		string text = null;
		try
		{
			text = typeof(Tracer).Assembly.GetName().Name;
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "Prizma.Base";
		}
		Tr = new TraceSource(text, SourceLevels.All);
		ClearListeners();
	}

	public static void AddListener(TraceListener traceListener)
	{
		if (traceListener != null)
		{
			Tr.Listeners.Add(traceListener);
		}
	}

	public static void RemoveListener(TraceListener traceListener)
	{
		if (traceListener != null)
		{
			Tr.Listeners.Remove(traceListener);
		}
	}

	public static void ClearListeners()
	{
		Tr.Listeners.Clear();
	}
}
