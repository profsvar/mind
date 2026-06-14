namespace Prizma.Device.LS2D;

public class CommandResult
{
	public static readonly CommandResult SucceededResult = new CommandResult(succeeded: true);

	public static readonly CommandResult TimedoutResult = new CommandResult(succeeded: false, timedout: true);

	public static readonly CommandResult CanceledResult = new CommandResult(succeeded: false, timedout: false, canceled: true);

	public static readonly CommandResult ErrorResult = new CommandResult(succeeded: false);

	public virtual bool Succeeded { get; }

	public virtual bool Timedout { get; }

	public virtual bool Canceled { get; }

	public CommandResult(bool succeeded, bool timedout = false, bool canceled = false)
	{
		Succeeded = succeeded;
		Timedout = timedout;
		Canceled = canceled;
	}
}
