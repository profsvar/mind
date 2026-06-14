using System.Diagnostics;

namespace Prizma.Device.LS2D;

internal interface IDeviceTracingLevels
{
	TraceEventType SuccessCommands { get; }

	TraceEventType TimedOutCommands { get; }
}
