namespace Prizma.Device.LS2D;

internal sealed class SetSmoothingStateCmd : Command
{
	private static readonly byte[] _requestOff = new byte[4] { 129, 64, 1, 1 };

	private static readonly byte[] _requestOn = new byte[4] { 129, 64, 1, 0 };

	private static readonly SetSmoothingStateCmd _instanceEnable = new SetSmoothingStateCmd(_requestOn);

	private static readonly SetSmoothingStateCmd _instanceDisable = new SetSmoothingStateCmd(_requestOff);

	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetSmoothingState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2116);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings => true;

	private SetSmoothingStateCmd(byte[] request)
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

	public static SetSmoothingStateCmd GetInstance(bool state)
	{
		if (!state)
		{
			return _instanceDisable;
		}
		return _instanceEnable;
	}
}
