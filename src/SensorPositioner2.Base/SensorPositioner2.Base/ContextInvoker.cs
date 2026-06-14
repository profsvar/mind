using System;
using System.Threading;
using System.Threading.Tasks;

namespace SensorPositioner2.Base;

public sealed class ContextInvoker : IContextInvoker
{
	private readonly TaskScheduler _taskScheduler;

	private readonly Task _completedTask;

	public ContextInvoker(TaskScheduler taskScheduler)
	{
		_taskScheduler = taskScheduler ?? throw new ArgumentNullException();
		_completedTask = Task.CompletedTask;
	}

	public Action<object, T> EventMethod<T>(Action<T> action)
	{
		Action<Task, object> task = delegate(Task t, object p)
		{
			action((T)p);
		};
		return delegate(object o, T t)
		{
			_completedTask.ContinueWith(task, t, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, _taskScheduler);
		};
	}

	public void RunAction(Action action)
	{
		_completedTask.ContinueWith(delegate
		{
			action();
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, _taskScheduler);
	}
}
