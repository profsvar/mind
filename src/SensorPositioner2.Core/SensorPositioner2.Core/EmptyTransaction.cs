namespace SensorPositioner2.Core;

internal sealed class EmptyTransaction : ITransactable
{
	public static EmptyTransaction Instance { get; } = new EmptyTransaction();


	private EmptyTransaction()
	{
	}

	public void Commit()
	{
	}

	public void Rollback()
	{
	}
}
