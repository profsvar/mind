namespace Prizma.Device.LS2D;

public class RunMotorCmdResult : CommandResult
{
	public static readonly RunMotorCmdResult TargetReachedResult = new RunMotorCmdResult(repositioned: false);

	public static readonly RunMotorCmdResult RepositionedResult = new RunMotorCmdResult(repositioned: true);

	public bool Repositioned { get; }

	internal RunMotorCmdResult(bool repositioned)
		: base(succeeded: true)
	{
		Repositioned = repositioned;
	}
}
