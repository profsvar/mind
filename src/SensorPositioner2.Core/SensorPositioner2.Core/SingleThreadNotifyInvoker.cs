using System;

namespace SensorPositioner2.Core;

internal sealed class SingleThreadNotifyInvoker : IMethodInvoker<int>, IDisposable
{
	private readonly SingleThreadInvoker<int> _notifyInvoker;

	public SingleThreadNotifyInvoker()
	{
		_notifyInvoker = new SingleThreadInvoker<int>();
	}

	public void Run(Action<int> action, int param)
	{
		SingleThreadInvoker<int>.InvokerData data = new SingleThreadInvoker<int>.InvokerData(action, param);
		_notifyInvoker.Queue(data);
	}

	public void Dispose()
	{
		_notifyInvoker.Dispose();
	}
}
