using System.Diagnostics;

namespace Prizma.Device.LS2D;

internal interface ITraceable
{
	void Trace(TraceEventType type, int key);

	void Trace(TraceEventType type, int key, object arg1);

	void Trace(TraceEventType type, int key, object arg1, object arg2);
}
