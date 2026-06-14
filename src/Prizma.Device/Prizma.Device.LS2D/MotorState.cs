namespace Prizma.Device.LS2D;

public struct MotorState
{
	public int Position { get; }

	public int EncPosition { get; }

	public int EncMarkPosition { get; }

	public bool SwA { get; }

	public bool SwB { get; }

	public bool IsRunning { get; }

	public bool Mark { get; }

	public MotorState(int position, int encPosition, int encMarkPosition, bool swA, bool swB, bool isRunning, bool mark)
	{
		Position = position;
		EncPosition = encPosition;
		EncMarkPosition = encMarkPosition;
		SwA = swA;
		SwB = swB;
		IsRunning = isRunning;
		Mark = mark;
	}
}
