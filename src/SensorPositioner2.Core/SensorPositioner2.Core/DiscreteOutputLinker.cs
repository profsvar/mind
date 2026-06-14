using System;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal sealed class DiscreteOutputLinker : IExternalSystemLinker
{
	private readonly Task<IExternalSystemState> _cachedTask;

	public ExternalSystemType Type => ExternalSystemType.DiscreteOutput;

	public DiscreteOutputLinker()
	{
		_cachedTask = Task.FromResult((IExternalSystemState)DiscreteOutputState.Instance);
	}

	public Task<IExternalSystemState> Link(int? sensorTimestamp, TimeSpan localTimestamp)
	{
		return _cachedTask;
	}

	public void CancelPendingLinkRequests()
	{
	}
}
