using System;
using System.Threading;

namespace Prizma.Device.LS2D;

internal sealed class StateTracker : IStateUpdatable
{
	private readonly Action _onChangeAction;

	private int _state = 1;

	public bool State => Interlocked.CompareExchange(ref _state, 0, 0) == 1;

	public void UpdateState(bool value)
	{
		int num = (value ? 1 : 0);
		if (Interlocked.Exchange(ref _state, num) != num)
		{
			_onChangeAction();
		}
	}

	public StateTracker(Action onChangeAction)
	{
		_onChangeAction = onChangeAction ?? throw new ArgumentNullException();
	}
}
