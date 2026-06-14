using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal sealed class ExternalSystemContext
{
	private readonly Task<IExternalSystemState> _noStateTask;

	private readonly object _locker = new object();

	private readonly Dictionary<ExternalSystemType, IExternalSystemLinker> _linkers;

	private IExternalSystemLinker _currentLinker;

	public ExternalSystemContext()
	{
		_noStateTask = Task.FromResult<IExternalSystemState>(null);
		_linkers = new Dictionary<ExternalSystemType, IExternalSystemLinker>();
		foreach (ExternalSystemType value in Enum.GetValues(typeof(ExternalSystemType)))
		{
			_linkers[value] = null;
		}
	}

	public void AddLinker(IExternalSystemLinker linker)
	{
		if (linker == null)
		{
			throw new ArgumentNullException();
		}
		UpdateCurrentLinker(linker.Type, linker);
	}

	public void RemoveLinker(IExternalSystemLinker linker)
	{
		if (linker == null)
		{
			throw new ArgumentNullException();
		}
		UpdateCurrentLinker(linker.Type, null);
	}

	private void UpdateCurrentLinker(ExternalSystemType type, IExternalSystemLinker linker)
	{
		IExternalSystemLinker externalSystemLinker = null;
		lock (_locker)
		{
			_linkers[type] = linker;
			foreach (ExternalSystemType value in Enum.GetValues(typeof(ExternalSystemType)))
			{
				linker = _linkers[value];
				if (linker != null)
				{
					break;
				}
			}
			externalSystemLinker = Interlocked.Exchange(ref _currentLinker, linker);
		}
		if (externalSystemLinker != linker)
		{
			externalSystemLinker?.CancelPendingLinkRequests();
		}
	}

	public Task<IExternalSystemState> Link(int? sensorTimestamp, TimeSpan localTimestamp)
	{
		return Interlocked.CompareExchange(ref _currentLinker, null, null)?.Link(sensorTimestamp, localTimestamp) ?? _noStateTask;
	}

	public void CancelPendingLinkRequests()
	{
		Interlocked.CompareExchange(ref _currentLinker, null, null)?.CancelPendingLinkRequests();
	}
}
