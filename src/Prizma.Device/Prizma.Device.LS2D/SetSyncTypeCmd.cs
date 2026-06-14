using System;

namespace Prizma.Device.LS2D;

internal sealed class SetSyncTypeCmd : Command
{
	private static readonly byte[] _requestInternal = new byte[4] { 129, 34, 1, 1 };

	private static readonly byte[] _requestExternal = new byte[4] { 129, 34, 1, 2 };

	private static readonly SetSyncTypeCmd _instanceInternal = new SetSyncTypeCmd(_requestInternal);

	private static readonly SetSyncTypeCmd _instanceExternal = new SetSyncTypeCmd(_requestExternal);

	private readonly byte[] _request;

	public override CommandType Type => CommandType.SetSyncType;

	public override string Identity { get; } = MessagesLS.Msg.Get(2115);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings => true;

	private SetSyncTypeCmd(byte[] request)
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

	public static SetSyncTypeCmd GetInstance(SyncType type)
	{
		return type switch
		{
			SyncType.Internal => _instanceInternal, 
			SyncType.External => _instanceExternal, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
