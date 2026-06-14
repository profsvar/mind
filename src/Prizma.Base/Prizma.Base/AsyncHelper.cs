using System;
using System.Threading;
using System.Threading.Tasks;

namespace Prizma.Base;

public static class AsyncHelper
{
	private sealed class BoolTaskHelper
	{
		internal sealed class FalseInstance
		{
			internal static readonly Task<bool> Instance;

			static FalseInstance()
			{
				Instance = createCompleted(result: false);
			}

			private FalseInstance()
			{
			}
		}

		internal sealed class TrueInstance
		{
			internal static readonly Task<bool> Instance;

			static TrueInstance()
			{
				Instance = createCompleted(result: true);
			}

			private TrueInstance()
			{
			}
		}

		internal sealed class CanceledInstance
		{
			internal static readonly Task<bool> Instance;

			static CanceledInstance()
			{
				Instance = createCanceled();
			}

			private CanceledInstance()
			{
			}
		}

		private static Task<bool> createCompleted(bool result)
		{
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			taskCompletionSource.TrySetResult(result);
			return taskCompletionSource.Task;
		}

		private static Task<bool> createCanceled()
		{
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			taskCompletionSource.TrySetCanceled();
			return taskCompletionSource.Task;
		}
	}

	public static Task<bool> TaskCompletedFalse => BoolTaskHelper.FalseInstance.Instance;

	public static Task<bool> TaskCompletedTrue => BoolTaskHelper.TrueInstance.Instance;

	public static Task<bool> BoolTaskCanceled => BoolTaskHelper.CanceledInstance.Instance;

	public static Task<T> GetCanceledTask<T>()
	{
		TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
		taskCompletionSource.TrySetCanceled();
		return taskCompletionSource.Task;
	}

	public static Task<T> GetTaskFromResult<T>(T value)
	{
		TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
		taskCompletionSource.TrySetResult(value);
		return taskCompletionSource.Task;
	}

	public static Task StartNewTask(Action action)
	{
		return Task.Factory.StartNew(action, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	public static Task StartNewTask(Action<object> action, object state)
	{
		return Task.Factory.StartNew(action, state, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	public static Task<TResult> StartNewTask<TResult>(Func<TResult> function)
	{
		return Task.Factory.StartNew(function, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	public static Task<TResult> StartNewTask<TResult>(Func<object, TResult> function, object state)
	{
		return Task.Factory.StartNew(function, state, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	public static void SignalEventWaitHandle(bool signal, EventWaitHandle eventWaitHandle)
	{
		if (eventWaitHandle == null)
		{
			return;
		}
		try
		{
			if (signal)
			{
				eventWaitHandle.Set();
			}
			else
			{
				eventWaitHandle.Reset();
			}
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public static bool TaskWait(Task task, int timeout)
	{
		try
		{
			return task.Wait(timeout);
		}
		catch
		{
			return false;
		}
	}

	public static bool TaskWait<T>(Task<T> task, int timeout)
	{
		try
		{
			return task.Wait(timeout);
		}
		catch
		{
			return false;
		}
	}

	public static void SetTCSOnTaskCompletion<T>(Task<T> task, TaskCompletionSource<T> tcs)
	{
		if (task == null || tcs == null)
		{
			throw new ArgumentNullException();
		}
		task.ContinueWith(delegate(Task<T> t)
		{
			PropagateTaskStatus(t, tcs);
		});
	}

	public static void PropagateTaskStatus<T>(Task<T> task, TaskCompletionSource<T> tcs)
	{
		if (task == null || tcs == null)
		{
			throw new ArgumentNullException();
		}
		if (task.Status == TaskStatus.RanToCompletion)
		{
			tcs.TrySetResult(task.Result);
			return;
		}
		if (task.IsCanceled)
		{
			tcs.TrySetCanceled();
			return;
		}
		if (task.IsFaulted)
		{
			tcs.TrySetException(task.Exception.InnerExceptions);
			return;
		}
		throw new InvalidOperationException();
	}
}
