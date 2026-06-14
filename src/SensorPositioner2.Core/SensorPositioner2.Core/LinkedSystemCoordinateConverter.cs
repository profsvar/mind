using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class LinkedSystemCoordinateConverter
{
	private readonly Vertex2F3 _localBaseLink;

	public LocalCoordinateConverter LocalCoordinateConverter { get; }

	public ExternalCoordinateConverter ExternalCoordinateConverter { get; }

	public Vertex2F LocalLink { get; }

	public LinkedSystemCoordinateConverter(LocalCoordinateConverter localCoordinateConverter, ExternalCoordinateConverter externalCoordinateConverter, Vertex2F localLink)
	{
		if (localCoordinateConverter == null || externalCoordinateConverter == null)
		{
			throw new ArgumentNullException();
		}
		LocalCoordinateConverter = localCoordinateConverter;
		ExternalCoordinateConverter = externalCoordinateConverter;
		_localBaseLink = localCoordinateConverter.ToBase(localLink);
		LocalLink = localLink;
	}

	public LinkedSystemCoordinateConverter WithLocalLink(Vertex2F localLink)
	{
		return new LinkedSystemCoordinateConverter(LocalCoordinateConverter, ExternalCoordinateConverter, localLink);
	}

	public Vertex2F3 LocalToExternal(Vertex2F local, Vertex2F3 currentExternal)
	{
		Vertex2F3 vertex2F = LocalCoordinateConverter.ToBase(local);
		Vertex2F3 p = ExternalCoordinateConverter.ToBase(currentExternal).Add(vertex2F.Sub(_localBaseLink));
		return ExternalCoordinateConverter.ToExternal(p);
	}

	public Vertex2F3 ExternalToLocal(Vertex2F3 external, Vertex2F3 currentExternal)
	{
		Vertex2F3 vertex2F = ExternalCoordinateConverter.ToBase(external);
		Vertex2F3 v = ExternalCoordinateConverter.ToBase(currentExternal);
		Vertex2F3 p = _localBaseLink.Add(vertex2F.Sub(v));
		return LocalCoordinateConverter.ToLocal(p);
	}

	public Vertex2F3 LocalToExternalDelta(Vertex2F local)
	{
		Vertex2F3 p = LocalCoordinateConverter.ToBase(local).Sub(_localBaseLink);
		return ExternalCoordinateConverter.ToExternal(p);
	}

	public Vertex2F3 ExternalToLocalProjection(Vertex2F3 externalVector)
	{
		Vertex2F3 v = ExternalCoordinateConverter.ToBase(externalVector);
		Vertex2F3 p = LocalCoordinateConverter.ZProjectionToLocal(v);
		return LocalCoordinateConverter.ToLocal(p);
	}
}
