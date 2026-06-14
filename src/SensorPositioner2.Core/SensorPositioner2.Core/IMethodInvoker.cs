using System;

namespace SensorPositioner2.Core;

internal interface IMethodInvoker<T>
{
	void Run(Action<T> action, T param);
}
