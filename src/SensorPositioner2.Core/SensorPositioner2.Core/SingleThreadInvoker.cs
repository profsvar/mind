using System;
using System.Collections.Concurrent;
using System.Threading;

namespace SensorPositioner2.Core;

internal sealed class SingleThreadInvoker<T> : IDisposable
{
	public struct InvokerData
	{
		public Action<T> Action { get; }

		public T Param { get; }

		public InvokerData(Action<T> action, T param)
		{
			Action = action;
			Param = param;
		}
	}

	private readonly BlockingCollection<InvokerData> _store = new BlockingCollection<InvokerData>();

	private readonly Thread _thread;

	private int _isDisposed;

	public bool IsDisposed => Interlocked.CompareExchange(ref _isDisposed, 1, 1) == 1;

	public SingleThreadInvoker(bool haltQueueOnDispose = false)
	{
		SingleThreadInvoker<T> singleThreadInvoker = this;
		_thread = new Thread((ThreadStart)delegate
		{
			foreach (InvokerData item in singleThreadInvoker._store.GetConsumingEnumerable())
			{
				if (haltQueueOnDispose && singleThreadInvoker.IsDisposed)
				{
					break;
				}
				item.Action(item.Param);
			}
			singleThreadInvoker._store.Dispose();
		});
		_thread.IsBackground = true;
		_thread.Start();
	}

	public void Queue(InvokerData data)
	{
		_store.Add(data);
	}

	public void Dispose()
	{
		if (Interlocked.CompareExchange(ref _isDisposed, 1, 0) == 0)
		{
			_store.CompleteAdding();
		}
	}
}
