using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ExternalModbusCoordinateConverter : IModbusCoordinateConverter
{
	private readonly IExternalSystemState _externalSystemState;

	private readonly LinkedSystemCoordinateConverter _coordinateConverter;

	public ExternalModbusCoordinateConverter(IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter)
	{
		_externalSystemState = externalSystemState;
		_coordinateConverter = coordinateConverter;
	}

	public VertexF GetPoint(Vertex2F source)
	{
		IExternalSystemState externalSystemState = _externalSystemState;
		if (externalSystemState != null && externalSystemState.Type == ExternalSystemType.TcpModbus)
		{
			Vertex2F3 currentExternal = _externalSystemState.WeldingTorchPosition.WithZ(_externalSystemState.PositionAlongTheWeld);
			return ((Vertex2F)_coordinateConverter.LocalToExternal(source, currentExternal)).ToVertexF;
		}
		return VertexF.Invalid;
	}
}
