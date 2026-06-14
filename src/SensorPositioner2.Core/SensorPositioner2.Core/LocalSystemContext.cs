using System;
using System.Diagnostics;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal sealed class LocalSystemContext
{
	private readonly GeneralParam _generalParam;

	private readonly long _startupTimestamp;

	private readonly Func<long, long> _stopwatchToTimeSpanTicks;

	private readonly object _locker = new object();

	private double _speed;

	private double _positionAlongTheWeld;

	private TimeSpan _speedChangeTimestamp;

	public TimeSpan Timestamp
	{
		get
		{
			long arg = checked(Stopwatch.GetTimestamp() - _startupTimestamp);
			return new TimeSpan(_stopwatchToTimeSpanTicks(arg));
		}
	}

	public LocalSystemContext()
	{
		_startupTimestamp = Stopwatch.GetTimestamp();
		if (Stopwatch.Frequency == 10000000)
		{
			_stopwatchToTimeSpanTicks = (long v) => v;
		}
		else
		{
			long num = Utils.GreatestCommonDivisor(Stopwatch.Frequency, 10000000L);
			long a = 10000000 / num;
			long b = Stopwatch.Frequency / num;
			_stopwatchToTimeSpanTicks = (long v) => checked(v * a) / b;
		}
		_generalParam = Sys.Instance.ParamSource.General;
		_speedChangeTimestamp = TimeSpan.Zero;
		_speed = _generalParam.Speed;
		_generalParam.ParamChanged += ParamChanged;
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 8)
		{
			UpdateSpeed(_generalParam.Speed);
		}
	}

	private void UpdateSpeed(double speed)
	{
		TimeSpan timestamp = Timestamp;
		lock (_locker)
		{
			double positionAlongTheWeld = GetPositionAlongTheWeld(timestamp);
			_speed = speed;
			_positionAlongTheWeld = positionAlongTheWeld;
			_speedChangeTimestamp = timestamp;
		}
	}

	public double GetPositionAlongTheWeld(TimeSpan timestamp)
	{
		lock (_locker)
		{
			double num = (timestamp - _speedChangeTimestamp).TotalSeconds;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return _positionAlongTheWeld + _speed * num;
		}
	}
}
