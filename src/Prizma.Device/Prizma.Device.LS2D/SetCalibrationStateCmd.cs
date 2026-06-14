namespace Prizma.Device.LS2D;

internal sealed class SetCalibrationStateCmd : Command
{
	private static readonly byte[] _requestOff = new byte[4] { 129, 80, 1, 1 };

	private static readonly byte[] _requestOn = new byte[4] { 129, 80, 1, 0 };

	private static readonly SetCalibrationStateCmd _instanceEnable = new SetCalibrationStateCmd(_requestOn);

	private static readonly SetCalibrationStateCmd _instanceDisable = new SetCalibrationStateCmd(_requestOff);

	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetCalibrationState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2117);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings => true;

	private SetCalibrationStateCmd(byte[] request)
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

	public static SetCalibrationStateCmd GetInstance(bool state)
	{
		if (!state)
		{
			return _instanceDisable;
		}
		return _instanceEnable;
	}
}
