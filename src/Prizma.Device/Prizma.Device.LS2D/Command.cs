namespace Prizma.Device.LS2D;

internal abstract class Command
{
	public abstract CommandType Type { get; }

	public abstract string Identity { get; }

	public abstract byte[] RequestData { get; }

	public virtual CommandClass Class => CommandClass.Normal;

	public virtual bool UseRunningSettings => false;

	public virtual bool UseMeasurementHolder => false;

	public virtual bool UseTimestamp => false;

	public virtual bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.RequestData != null)
		{
			return RequestData[0] != anotherCommand.RequestData[0];
		}
		return true;
	}

	public virtual bool IsSuitableResponse(byte[] data)
	{
		if (data.Length != 0)
		{
			return data[0] == RequestData[0];
		}
		return false;
	}

	public virtual CommandResult ParseCommandResult(byte[] data)
	{
		return CommandResult.SucceededResult;
	}
}
