using System;
using System.Diagnostics;

namespace Prizma.Device.LS2D;

internal sealed class ReadMotorStateFlowCmd : Command
{
	private readonly Action<MotorPCBState> _action;

	private readonly object _locker = new object();

	private readonly Stopwatch _sw;

	public override CommandType Type => CommandType.ReadMotorStateFlow;

	public override string Identity { get; } = MessagesLS.Msg.Get(2167);


	public override byte[] RequestData => null;

	public override CommandClass Class => CommandClass.Flow;

	public long TimeSinceLastPart
	{
		get
		{
			lock (_locker)
			{
				return _sw.ElapsedMilliseconds;
			}
		}
	}

	public ReadMotorStateFlowCmd(Action<MotorPCBState> action)
	{
		_action = action ?? throw new ArgumentNullException();
		_sw = Stopwatch.StartNew();
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type != CommandType.ReadMotorStateFlow)
		{
			return anotherCommand.Type != CommandType.ReadMotorState;
		}
		return false;
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		return data.Length == 50;
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		lock (_locker)
		{
			_sw.Restart();
		}
		MotorPCBState obj = Utils.ParseMotorPCBState(data, 0);
		_action(obj);
		return null;
	}
}
