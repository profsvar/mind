using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Prizma.Base;

public sealed class SingleThreadTaskScheduler : TaskScheduler, IDisposable
{
	private readonly BlockingCollection<Task> _tasks = new BlockingCollection<Task>();

	private readonly Thread _thread;

	private int _isDisposed;

	public bool IsDisposed
	{
		get
		{
			return Interlocked.CompareExchange(ref _isDisposed, 1, 1) == 1;
		}
		private set
		{
			if (value)
			{
				Interlocked.CompareExchange(ref _isDisposed, 1, 0);
			}
			else
			{
				Interlocked.CompareExchange(ref _isDisposed, 0, 1);
			}
		}
	}

	private bool SetDisposedIfUnset => Interlocked.CompareExchange(ref _isDisposed, 1, 0) == 0;

	public override int MaximumConcurrencyLevel => 1;

	public SingleThreadTaskScheduler()
	{
		_thread = new Thread((ThreadStart)delegate
		{
			foreach (Task item in _tasks.GetConsumingEnumerable())
			{
				TryExecuteTask(item);
			}
			_tasks.Dispose();
		});
		_thread.IsBackground = true;
		_thread.Start();
	}

	protected override void QueueTask(Task task)
	{
		_tasks.Add(task);
	}

	protected override IEnumerable<Task> GetScheduledTasks()
	{
		return _tasks.ToArray();
	}

	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
	{
		if (taskWasPreviouslyQueued || Thread.CurrentThread != _thread)
		{
			return false;
		}
		return TryExecuteTask(task);
	}

	public void Dispose()
	{
		if (SetDisposedIfUnset)
		{
			_tasks.CompleteAdding();
		}
	}
}
