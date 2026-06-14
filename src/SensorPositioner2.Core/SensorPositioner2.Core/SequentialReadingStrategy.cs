using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class SequentialReadingStrategy : LS2DReadingStrategy
{
	private readonly int _readInterval;

	private readonly int _readFailDelay;

	private Task _readTask;

	private bool _readRunning;

	private Timer _readTimer;

	private object _readTimerObject;

	public SequentialReadingStrategy(SuperManager superManager, int readInterval)
		: base(superManager)
	{
		if (readInterval < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_readInterval = readInterval;
		_readFailDelay = Math.Max(readInterval, 20);
	}

	public abstract Task<bool> Read();

	protected override void StartReading()
	{
		if (!_readRunning)
		{
			_readRunning = true;
			if (_readTask == null)
			{
				_readTimerObject = new object();
				_readTimer = new Timer(ReadTimerElapsed, _readTimerObject, 0, -1);
			}
		}
	}

	private void ReadTimerElapsed(object state)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		lock (_locker)
		{
			if (!_readRunning || state != _readTimerObject)
			{
				return;
			}
			_readTask = tcs.Task;
		}
		Read().ContinueWith(delegate(Task<bool> t)
		{
			int dueTime = ((t.Status == TaskStatus.RanToCompletion && t.Result) ? _readInterval : _readFailDelay);
			tcs.TrySetResult(result: true);
			lock (_locker)
			{
				_readTask = null;
				if (_readRunning)
				{
					if (state == _readTimerObject)
					{
						_readTimer.Change(dueTime, -1);
					}
					else if (_readTimer == null)
					{
						_readTimerObject = new object();
						_readTimer = new Timer(ReadTimerElapsed, _readTimerObject, dueTime, -1);
					}
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	protected override void StopReading()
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

	public override Task Unload()
	{
		Task readTask;
		lock (_locker)
		{
			StopReading();
			readTask = _readTask;
		}
		return readTask ?? AsyncHelper.TaskCompletedTrue;
	}
}
