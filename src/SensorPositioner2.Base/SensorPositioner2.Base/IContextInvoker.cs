using System;

namespace SensorPositioner2.Base;

public interface IContextInvoker
{
	Action<object, T> EventMethod<T>(Action<T> action);

	void RunAction(Action action);
}
