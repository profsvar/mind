namespace Prizma.Device.LS2D;

public struct MotorSettings
{
	public uint Speed { get; }

	public uint Acceleration { get; }

	public MotorSettings(uint speed, uint acceleration)
	{
		Speed = speed;
		Acceleration = acceleration;
	}
}
