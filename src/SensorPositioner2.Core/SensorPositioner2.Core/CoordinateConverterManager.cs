using System;
using System.Collections.Generic;
using System.Threading;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class CoordinateConverterManager
{
	private static readonly Dictionary<ExternalSystemType, Func<ParamSource, Vertex2F>> _targetExtractors;

	private LinkedSystemCoordinateConverter _coordinateConverter;

	static CoordinateConverterManager()
	{
		_targetExtractors = new Dictionary<ExternalSystemType, Func<ParamSource, Vertex2F>>
		{
			{
				ExternalSystemType.TcpModbus,
				(ParamSource p) => p.TcpModbus.Target
			},
			{
				ExternalSystemType.MotorPCB,
				(ParamSource p) => p.MotorPCB.Target
			},
			{
				ExternalSystemType.DiscreteOutput,
				(ParamSource p) => p.DiscreteOutput.Target
			}
		};
	}

	public CoordinateConverterManager(LocalCoordinateConverter localCoordinateConverter, ExternalCoordinateConverter externalCoordinateConverter)
	{
		_coordinateConverter = new LinkedSystemCoordinateConverter(localCoordinateConverter, externalCoordinateConverter, Vertex2F.Invalid);
	}

	public LinkedSystemCoordinateConverter GetConverter(ExternalSystemType type, ParamSource param = null)
	{
		if (param == null)
		{
			param = Sys.Instance.ParamSource;
		}
		Func<ParamSource, Vertex2F> value;
		Vertex2F vertex2F = (_targetExtractors.TryGetValue(type, out value) ? value(param) : Vertex2F.Invalid);
		LinkedSystemCoordinateConverter linkedSystemCoordinateConverter = Interlocked.CompareExchange(ref _coordinateConverter, null, null);
		if (!linkedSystemCoordinateConverter.LocalLink.Equals(vertex2F))
		{
			linkedSystemCoordinateConverter = linkedSystemCoordinateConverter.WithLocalLink(vertex2F);
			Interlocked.Exchange(ref _coordinateConverter, linkedSystemCoordinateConverter);
		}
		return linkedSystemCoordinateConverter;
	}
}
