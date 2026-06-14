using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal class SensorTempMonitor : IDisposable
{
	private readonly SuperManager _superManager;

	private readonly int _interval;

	private readonly object _locker = new object();

	private bool _readRunning;

	private Timer _readTimer;

	private object _readTimerObject;

	private bool _isClosed;

	public SensorTempMonitor(SuperManager superManager, int interval)
	{
		_superManager = superManager ?? throw new ArgumentNullException();
		if (interval < 20)
		{
			throw new ArgumentOutOfRangeException();
		}
		_interval = interval;
	}

	public void Start()
	{
		lock (_locker)
		{
			if (!_readRunning && !_isClosed && _superManager.SensorHasThermostat)
			{
				_readRunning = true;
				_readTimerObject = new object();
				_readTimer = new Timer(readTimerElapsed, _readTimerObject, 0, -1);
			}
		}
	}

	private void readTimerElapsed(object state)
	{
		lock (_locker)
		{
			if (state != _readTimerObject)
			{
				return;
			}
		}
		_superManager.ReadTemp().ContinueWith(delegate(Task<CommandResult> t)
		{
			double sensorTemp = ((t.Status != TaskStatus.RanToCompletion || !t.Result.Succeeded) ? double.NaN : ((ReadTemperatureCmdResult)t.Result).Temp);
			Sys.Instance.ShMem.SensorTemp = sensorTemp;
			lock (_locker)
			{
				if (state == _readTimerObject)
				{
					_readTimer.Change(_interval, -1);
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public void Stop()
	{
		lock (_locker)
		{
			stopReading();
		}
	}

	private void stopReading()
	{
		_readRunning = false;
		_readTimerObject = null;
		if (_readTimer != null)
		{
			_readTimer.Change(-1, -1);
			_readTimer.Dispose();
			_readTimer = null;
		}
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (!_isClosed)
			{
				_isClosed = true;
				stopReading();
			}
		}
	}
}
