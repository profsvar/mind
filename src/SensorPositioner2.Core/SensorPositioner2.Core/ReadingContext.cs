using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class ReadingContext : IAsyncClosable, IDisposable
{
	private readonly CancellationTokenSource _loadCts = new CancellationTokenSource();

	private readonly object _locker = new object();

	private IReadingStrategy _strategy;

	private IReadingStrategy _nextStrategy;

	private Task _loadTask;

	private Task _closeTask;

	private bool _isStrategyLoaded;

	private bool _isClosed;

	public void UpdateStrategy(IReadingStrategy strategy)
	{
		if (strategy == null)
		{
			throw new ArgumentNullException();
		}
		IReadingStrategy strategy2;
		TaskCompletionSource<bool> taskCompletionSource;
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			if (strategy == _strategy)
			{
				_nextStrategy = null;
				return;
			}
			if (!_isStrategyLoaded && _strategy != null)
			{
				_nextStrategy = strategy;
				return;
			}
			_isStrategyLoaded = false;
			strategy2 = _strategy;
			_strategy = strategy;
			_nextStrategy = null;
			taskCompletionSource = new TaskCompletionSource<bool>();
			_loadTask = taskCompletionSource.Task;
		}
		ChangeStrategy(strategy2, strategy, taskCompletionSource, _loadCts.Token);
	}

	private void ChangeStrategy(IReadingStrategy oldStrategy, IReadingStrategy strategy, TaskCompletionSource<bool> tcs, CancellationToken cToken)
	{
		Task task;
		lock (_locker)
		{
			if (oldStrategy != null)
			{
				oldStrategy.IsEnabled = false;
				task = oldStrategy.Unload();
			}
			else
			{
				task = AsyncHelper.TaskCompletedTrue;
			}
		}
		task.ContinueWith(delegate
		{
			lock (_locker)
			{
				if (_isClosed)
				{
					_strategy = null;
					return AsyncHelper.TaskCompletedTrue;
				}
				if (_nextStrategy != null)
				{
					strategy = _nextStrategy;
					_strategy = _nextStrategy;
					_nextStrategy = null;
				}
				return strategy.Load(cToken);
			}
		}, TaskContinuationOptions.ExecuteSynchronously).Unwrap().ContinueWith(delegate
		{
			IReadingStrategy readingStrategy = null;
			lock (_locker)
			{
				if (!_isClosed)
				{
					if (_nextStrategy == null)
					{
						_isStrategyLoaded = true;
						_loadTask = null;
						strategy.IsEnabled = true;
					}
					else
					{
						readingStrategy = _nextStrategy;
						_strategy = _nextStrategy;
						_nextStrategy = null;
					}
				}
			}
			if (readingStrategy == null)
			{
				Sys.Instance.ShMem.CurrentStrategyType = strategy.StrategyType;
				tcs.TrySetResult(result: true);
			}
			else
			{
				ChangeStrategy(strategy, readingStrategy, tcs, cToken);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public void Dispose()
	{
		Close();
	}

	public Task Close()
	{
		IReadingStrategy strategy;
		Task loadTask;
		TaskCompletionSource<bool> taskCompletionSource;
		lock (_locker)
		{
			if (_isClosed)
			{
				return _closeTask;
			}
			_isClosed = true;
			_loadCts.Cancel();
			strategy = _strategy;
			loadTask = _loadTask;
			taskCompletionSource = new TaskCompletionSource<bool>();
			_closeTask = taskCompletionSource.Task;
		}
		CloseTask(loadTask, strategy, taskCompletionSource);
		return taskCompletionSource.Task;
	}

	private void CloseTask(Task loadTask, IReadingStrategy strategy, TaskCompletionSource<bool> tcs)
	{
		if (loadTask != null)
		{
			loadTask.ContinueWith(delegate
			{
				CloseTask1(strategy, tcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			CloseTask1(strategy, tcs);
		}
	}

	private void CloseTask1(IReadingStrategy strategy, TaskCompletionSource<bool> tcs)
	{
		if (strategy != null)
		{
			Task task;
			lock (_locker)
			{
				strategy.IsEnabled = false;
				task = strategy.Unload();
			}
			task.ContinueWith(delegate
			{
				CloseTask2(tcs);
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			CloseTask2(tcs);
		}
	}

	private void CloseTask2(TaskCompletionSource<bool> tcs)
	{
		_loadCts.Dispose();
		tcs.TrySetResult(result: true);
	}
}
