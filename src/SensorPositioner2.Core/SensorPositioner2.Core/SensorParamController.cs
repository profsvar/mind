using System;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal abstract class SensorParamController
{
	protected const int RetryInterval = 100;

	protected readonly SuperManager _superManager;

	protected readonly object _locker = new object();

	protected Task _updateTask;

	protected bool _inControl;

	protected virtual bool CanUpdate => _inControl;

	protected abstract bool TransferNextParam();

	protected abstract void ResetParam();

	protected abstract Task<CommandResult> SetParam();

	public SensorParamController(SuperManager superManager)
	{
		_superManager = superManager ?? throw new ArgumentNullException();
	}

	public virtual void TakeControl()
	{
		TaskCompletionSource<bool> tcs;
		lock (_locker)
		{
			if (_inControl)
			{
				return;
			}
			_inControl = true;
			if (_updateTask != null)
			{
				return;
			}
			ResetParam();
			if (!TryChangeState(out tcs))
			{
				return;
			}
		}
		Update(tcs);
	}

	protected virtual bool TryChangeState(out TaskCompletionSource<bool> tcs)
	{
		tcs = null;
		if (!CanUpdate || _updateTask != null || !TransferNextParam())
		{
			return false;
		}
		tcs = new TaskCompletionSource<bool>();
		_updateTask = tcs.Task;
		return true;
	}

	public virtual Task ReleaseControl()
	{
		lock (_locker)
		{
			_inControl = false;
			return _updateTask ?? AsyncHelper.TaskCompletedTrue;
		}
	}

	protected virtual void Update(TaskCompletionSource<bool> tcs)
	{
		SetParam().ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				NextUpdate(tcs);
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					NextUpdate(tcs, force: true);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	protected virtual void NextUpdate(TaskCompletionSource<bool> tcs, bool force = false)
	{
		bool flag = false;
		lock (_locker)
		{
			if (CanUpdate)
			{
				flag = TransferNextParam() || force;
			}
			if (!flag)
			{
				_updateTask = null;
			}
		}
		if (flag)
		{
			Update(tcs);
		}
		else
		{
			tcs.TrySetResult(result: true);
		}
	}
}
