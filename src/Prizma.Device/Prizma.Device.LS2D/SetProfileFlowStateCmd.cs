namespace Prizma.Device.LS2D;

internal sealed class SetProfileFlowStateCmd : Command
{
	private static readonly byte[] _requestOff = new byte[2] { 35, 0 };

	private static readonly byte[] _requestOn = new byte[2] { 35, 1 };

	private static readonly byte[] _requestOnWithSignalStrength = new byte[2] { 35, 17 };

	private static SetProfileFlowStateCmd _instanceEnable = new SetProfileFlowStateCmd(_requestOn);

	private static SetProfileFlowStateCmd _instanceDisable = new SetProfileFlowStateCmd(_requestOff);

	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetProfileFlowState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2108);


	public override byte[] RequestData => _request;

	private SetProfileFlowStateCmd(byte[] request)
	{
		_request = request;
	}

	public static SetProfileFlowStateCmd GetInstance(bool state, bool enableSignalStrength = false)
	{
		if (!state)
		{
			return _instanceDisable;
		}
		if (!enableSignalStrength)
		{
			return _instanceEnable;
		}
		return new SetProfileFlowStateCmd(_requestOnWithSignalStrength);
	}
}
