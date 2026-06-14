using System.Diagnostics;

namespace Prizma.Device.LS2D;

internal sealed class DetectorTracingLevels : IDeviceTracingLevels
{
	public static DetectorTracingLevels Instance { get; } = new DetectorTracingLevels();


	public TraceEventType SuccessCommands => TraceEventType.Verbose;

	public TraceEventType TimedOutCommands => TraceEventType.Verbose;

	private DetectorTracingLevels()
	{
	}
}
