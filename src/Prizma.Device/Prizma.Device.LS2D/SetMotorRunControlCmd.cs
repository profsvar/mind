namespace Prizma.Device.LS2D;

internal sealed class SetMotorRunControlCmd : Command
{
	private static readonly byte[] _requestOff = new byte[2] { 173, 1 };

	private static readonly byte[] _requestOn = new byte[2] { 173, 0 };

	private static readonly SetMotorRunControlCmd _instanceEnable = new SetMotorRunControlCmd(_requestOn);

	private static readonly SetMotorRunControlCmd _instanceDisable = new SetMotorRunControlCmd(_requestOff);

	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetMotorRunControl;

	public override string Identity { get; } = MessagesLS.Msg.Get(2163);


	public override byte[] RequestData => _request;

	private SetMotorRunControlCmd(byte[] request)
	{
		_request = request;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.Type == CommandType.StopMotor)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public static SetMotorRunControlCmd GetInstance(bool state)
	{
		if (!state)
		{
			return _instanceDisable;
		}
		return _instanceEnable;
	}
}
