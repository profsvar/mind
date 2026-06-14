namespace Prizma.Device.LS2D;

internal sealed class SetLaserStateCmd : Command
{
	private static readonly byte[] _requestOff = new byte[4] { 129, 32, 1, 0 };

	private static readonly byte[] _requestOn = new byte[4] { 129, 32, 1, 1 };

	private static readonly SetLaserStateCmd _instanceEnable = new SetLaserStateCmd(_requestOn);

	private static readonly SetLaserStateCmd _instanceDisable = new SetLaserStateCmd(_requestOff);

	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetLaserState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2114);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings => true;

	private SetLaserStateCmd(byte[] request)
	{
		_request = request;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.UseRunningSettings)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public static SetLaserStateCmd GetInstance(bool state)
	{
		if (!state)
		{
			return _instanceDisable;
		}
		return _instanceEnable;
	}
}
