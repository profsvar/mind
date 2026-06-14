using System;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal interface ISensorParamControllable : IDisposable
{
	SensorParamType Type { get; }

	Task TakeControl();

	Task TakeControlWithSingleParam(object param);

	Task ReleaseControl();
}
