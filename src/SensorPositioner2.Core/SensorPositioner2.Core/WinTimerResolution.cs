using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace SensorPositioner2.Core;

internal sealed class WinTimerResolution : ISysTimerResolution
{
	private struct TimeCaps
	{
		public uint wPeriodMin;

		public uint wPeriodMax;
	}

	private const string DLL = "winmm.dll";

	private int _lastValue;

	public uint? MinValue { get; }

	public uint? MaxValue { get; }

	public WinTimerResolution()
	{
		TimeCaps timeCaps = default(TimeCaps);
		if (timeGetDevCaps(ref timeCaps, checked((uint)Marshal.SizeOf<TimeCaps>())) == 0)
		{
			MinValue = timeCaps.wPeriodMin;
			MaxValue = timeCaps.wPeriodMax;
		}
	}

	public bool Set(int ms)
	{
		if (ms <= 0 || (MinValue.HasValue && (!(ms >= MinValue) || !(ms <= MaxValue))))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (Interlocked.CompareExchange(ref _lastValue, ms, 0) != 0)
		{
			throw new InvalidOperationException();
		}
		return timeBeginPeriod(checked((uint)ms)) == 0;
	}

	public void Restore()
	{
		int num = Interlocked.Exchange(ref _lastValue, 0);
		if (num != 0)
		{
			timeEndPeriod(checked((uint)num));
		}
	}

	[DllImport("winmm.dll", SetLastError = true)]
	private static extern uint timeGetDevCaps(ref TimeCaps timeCaps, uint sizeTimeCaps);

	[DllImport("winmm.dll", SetLastError = true)]
	private static extern uint timeBeginPeriod(uint msec);

	[DllImport("winmm.dll", SetLastError = true)]
	private static extern uint timeEndPeriod(uint msec);
}
