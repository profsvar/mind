namespace Prizma.Device.LS2D;

public class ReadTemperatureCmdResult : CommandResult
{
	public double Temp { get; }

	internal ReadTemperatureCmdResult(double temp)
		: base(succeeded: true)
	{
		Temp = temp;
	}
}
