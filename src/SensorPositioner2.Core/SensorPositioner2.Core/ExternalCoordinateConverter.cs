using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class ExternalCoordinateConverter
{
	private readonly double[] _m;

	public ExternalCoordinateConfig Config { get; }

	public ExternalCoordinateConverter(ExternalCoordinateConfig config)
	{
		Config = config ?? throw new ArgumentNullException();
		GetSinCos(config.Angle, out var sin, out var cos);
		_m = new double[9]
		{
			cos,
			checked(-sin),
			0.0,
			sin,
			cos,
			0.0,
			0.0,
			0.0,
			1.0
		};
	}

	private static void GetSinCos(int angle, out int sin, out int cos)
	{
		if (Math.Abs(angle) == 90)
		{
			cos = 0;
			sin = ((angle == 90) ? 1 : (-1));
		}
		else
		{
			sin = 0;
			cos = ((angle == 0) ? 1 : (-1));
		}
	}

	public Vertex2F3 ToBase(Vertex2F3 p)
	{
		if (Config.IsLeftHanded)
		{
			p = new Vertex2F3(p.X, 0.0 - p.Y, p.Z);
		}
		double x = p.X * _m[0] + p.Y * _m[1];
		double y = p.X * _m[3] + p.Y * _m[4];
		double z = p.Z;
		return new Vertex2F3(x, y, z);
	}

	public Vertex2F3 ToExternal(Vertex2F3 p)
	{
		double x = p.X * _m[0] + p.Y * _m[3];
		double num = p.X * _m[1] + p.Y * _m[4];
		double z = p.Z;
		if (Config.IsLeftHanded)
		{
			num = 0.0 - num;
		}
		return new Vertex2F3(x, num, z);
	}
}
