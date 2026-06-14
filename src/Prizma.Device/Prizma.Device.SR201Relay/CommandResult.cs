using System;

namespace Prizma.Device.SR201Relay;

public struct CommandResult
{
	private readonly int _state;

	public readonly bool Succeeded;

	public readonly bool Canceled;

	public static CommandResult CanceledComandResult { get; } = new CommandResult(succeeded: false, canceled: true);


	internal CommandResult(bool succeeded = true, bool canceled = false, int state = 0)
	{
		Succeeded = succeeded;
		Canceled = canceled;
		_state = state;
	}

	public RelayState GetState(Relay relay)
	{
		if (relay < Relay.One || relay > Relay.Eight)
		{
			throw new ArgumentOutOfRangeException();
		}
		return (RelayState)((_state >> (int)checked(relay - 1)) & 1);
	}
}
