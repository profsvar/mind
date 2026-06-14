using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal static class LS2DUtils
{
	public const int CommandRetryInterval = 100;

	public static void RunCommandWithRetry(Func<Task<CommandResult>> func, TaskCompletionSource<CommandResult> tcs, CancellationToken cToken)
	{
		if (cToken.IsCancellationRequested)
		{
			tcs.TrySetResult(CommandResult.CanceledResult);
			return;
		}
		func().ContinueWith(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion;
			if (flag && t.Result.Succeeded)
			{
				tcs.TrySetResult(t.Result);
			}
			else if (flag && t.Result.Timedout)
			{
				RunCommandWithRetry(func, tcs, cToken);
			}
			else
			{
				Task.Delay(100, cToken).ContinueWith(delegate
				{
					RunCommandWithRetry(func, tcs, cToken);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public static void RunCommandWithRetry(Func<Task<CommandResult>> func, TaskCompletionSource<CommandResult> tcs, int maxAttempts)
	{
		if (maxAttempts <= 0)
		{
			tcs.TrySetResult(CommandResult.CanceledResult);
			return;
		}
		func().ContinueWith(checked(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion;
			if (flag && t.Result.Succeeded)
			{
				tcs.TrySetResult(t.Result);
			}
			else if (flag && t.Result.Timedout)
			{
				RunCommandWithRetry(func, tcs, maxAttempts - 1);
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					RunCommandWithRetry(func, tcs, maxAttempts - 1);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}), TaskContinuationOptions.ExecuteSynchronously);
	}

	public static void RunCommandWithRetry<T>(Func<T, Task<CommandResult>> func, T param, TaskCompletionSource<CommandResult> tcs, CancellationToken cToken)
	{
		if (cToken.IsCancellationRequested)
		{
			tcs.TrySetResult(CommandResult.CanceledResult);
			return;
		}
		func(param).ContinueWith(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion;
			if (flag && t.Result.Succeeded)
			{
				tcs.TrySetResult(t.Result);
			}
			else if (flag && t.Result.Timedout)
			{
				RunCommandWithRetry(func, param, tcs, cToken);
			}
			else
			{
				Task.Delay(100, cToken).ContinueWith(delegate
				{
					RunCommandWithRetry(func, param, tcs, cToken);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public static void RunCommandWithRetry<T>(Func<T, Task<CommandResult>> func, T param, TaskCompletionSource<CommandResult> tcs, int maxAttempts)
	{
		if (maxAttempts <= 0)
		{
			tcs.TrySetResult(CommandResult.CanceledResult);
			return;
		}
		func(param).ContinueWith(checked(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion;
			if (flag && t.Result.Succeeded)
			{
				tcs.TrySetResult(t.Result);
			}
			else if (flag && t.Result.Timedout)
			{
				RunCommandWithRetry(func, param, tcs, maxAttempts - 1);
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					RunCommandWithRetry(func, param, tcs, maxAttempts - 1);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}), TaskContinuationOptions.ExecuteSynchronously);
	}
}
