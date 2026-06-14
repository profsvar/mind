using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class AvaloniaMessages : IMessageLoadable
{
	public static AvaloniaMessages Instance { get; } = new AvaloniaMessages();


	public IMessages Msg { get; set; } = new EmptyMessages();


	private AvaloniaMessages()
	{
	}

	public void Load(IMessages messages)
	{
		Msg = messages;
	}
}
