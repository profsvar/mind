namespace Prizma.Device.LS2D;

internal sealed class RetainMeasurementCmd : Command
{
	private static readonly byte[] _request = new byte[1] { 32 };

	public static RetainMeasurementCmd Instance { get; } = new RetainMeasurementCmd();


	public override CommandType Type => CommandType.RetainMeasurement;

	public override string Identity { get; } = MessagesLS.Msg.Get(2105);


	public override byte[] RequestData => _request;

	public override bool UseMeasurementHolder => true;

	private RetainMeasurementCmd()
	{
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (anotherCommand.UseMeasurementHolder)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}
}
