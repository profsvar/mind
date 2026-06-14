using System;

namespace SensorPositioner2.Core;

internal sealed class BasicNotifyInvoker : IMethodInvoker<int>
{
	public static BasicNotifyInvoker Instance { get; } = new BasicNotifyInvoker();


	private BasicNotifyInvoker()
	{
	}

	public void Run(Action<int> action, int param)
	{
		action(param);
	}
}
