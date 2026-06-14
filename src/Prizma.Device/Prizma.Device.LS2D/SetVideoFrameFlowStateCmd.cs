namespace Prizma.Device.LS2D;

internal sealed class SetVideoFrameFlowStateCmd : Command
{
	private static readonly byte[] _requestOff = new byte[2] { 37, 0 };

	private static readonly byte[] _requestOn = new byte[2] { 37, 1 };

	private readonly byte[] _request;

	public static SetVideoFrameFlowStateCmd InstanceEnable { get; } = new SetVideoFrameFlowStateCmd(state: true);


	public static SetVideoFrameFlowStateCmd InstanceDisable { get; } = new SetVideoFrameFlowStateCmd(state: false);


	public override CommandType Type => CommandType.SetVideoFrameFlowState;

	public override string Identity { get; } = MessagesLS.Msg.Get(2111);


	public override byte[] RequestData => _request;

	private SetVideoFrameFlowStateCmd(bool state)
	{
		_request = (state ? _requestOn : _requestOff);
	}
}
