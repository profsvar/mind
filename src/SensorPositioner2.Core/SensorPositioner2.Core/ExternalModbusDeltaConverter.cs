using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ExternalModbusDeltaConverter : IModbusCoordinateConverter
{
	private readonly IExternalSystemState _externalSystemState;

	private readonly LinkedSystemCoordinateConverter _coordinateConverter;

	public ExternalModbusDeltaConverter(IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter)
	{
		_externalSystemState = externalSystemState;
		_coordinateConverter = coordinateConverter;
	}

	public VertexF GetPoint(Vertex2F source)
	{
		IExternalSystemState externalSystemState = _externalSystemState;
		if (externalSystemState != null && externalSystemState.Type == ExternalSystemType.TcpModbus)
		{
			return ((Vertex2F)_coordinateConverter.LocalToExternalDelta(source)).ToVertexF;
		}
		return VertexF.Invalid;
	}
}
