using System;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class TcpModbusLinker : IExternalSystemLinker
{
	public ExternalSystemType Type => ExternalSystemType.TcpModbus;

	public Task<IExternalSystemState> Link(int? sensorTimestamp, TimeSpan localTimestamp)
	{
		Vertex2F3 externalCoordinate = Sys.Instance.ShMem.ExternalCoordinate;
		return Task.FromResult((IExternalSystemState)new TcpModbusState(new Vertex2F(externalCoordinate.X, externalCoordinate.Y), externalCoordinate.Z));
	}

	public void CancelPendingLinkRequests()
	{
	}
}
