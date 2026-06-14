namespace Prizma.Device.LS2D;

internal sealed class SetMotorFlowStateCmd : Command
{
	private static readonly byte[] _requestOff = new byte[2] { 35, 0 };

	private static readonly byte[] _requestOn = new byte[2] { 35, 1 };

	private readonly byte[] _request;

	public static SetMotorFlowStateCmd InstanceEnable { get; } = new SetMotorFlowStateCmd(state: true);


	public static SetMotorFlowStateCmd InstanceDisable { get; } = new SetMotorFlowStateCmd(state: false);


	public override CommandType Type => CommandType.SetMotorFlowState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2166);


	public override byte[] RequestData => _request;

	private SetMotorFlowStateCmd(bool state)
	{
		_request = (state ? _requestOn : _requestOff);
	}

	public override bool IsSuitableResponse(byte[] data)
	{
		if (data.Length == 1)
		{
			return data[0] == RequestData[0];
		}
		return false;
	}
}
