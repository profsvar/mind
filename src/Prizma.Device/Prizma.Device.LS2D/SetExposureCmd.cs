namespace Prizma.Device.LS2D;

internal sealed class SetExposureCmd : Command
{
	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetExposure;

	public override string Identity { get; } = MessagesLS.Msg.Get(2113);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings => true;

	public SetExposureCmd(ushort exposure)
	{
		_request = new byte[5] { 129, 40, 2, 0, 0 };
		Device.EndianConv.Convert(exposure, _request, 3);
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.UseRunningSettings)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}
}
