namespace Prizma.Device.LS2D;

public class ReadMotorSettingsCmdResult : CommandResult
{
	public MotorSettings Motor1Settings { get; }

	public MotorSettings Motor2Settings { get; }

	public MotorSettings Motor3Settings { get; }

	internal ReadMotorSettingsCmdResult(MotorSettings motor1Settings, MotorSettings motor2Settings, MotorSettings motor3Settings)
		: base(succeeded: true)
	{
		Motor1Settings = motor1Settings;
		Motor2Settings = motor2Settings;
		Motor3Settings = motor3Settings;
	}
}
