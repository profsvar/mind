using System;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal interface IExternalSystemLinker
{
	ExternalSystemType Type { get; }

	Task<IExternalSystemState> Link(int? sensorTimestamp, TimeSpan localTimestamp);

	void CancelPendingLinkRequests();
}
