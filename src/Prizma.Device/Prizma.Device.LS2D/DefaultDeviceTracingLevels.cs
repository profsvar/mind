using System.Diagnostics;

namespace Prizma.Device.LS2D;

internal sealed class DefaultDeviceTracingLevels : IDeviceTracingLevels
{
	public static DefaultDeviceTracingLevels Instance { get; } = new DefaultDeviceTracingLevels();


	public TraceEventType SuccessCommands => TraceEventType.Verbose;

	public TraceEventType TimedOutCommands => TraceEventType.Information;

	private DefaultDeviceTracingLevels()
	{
	}
}
