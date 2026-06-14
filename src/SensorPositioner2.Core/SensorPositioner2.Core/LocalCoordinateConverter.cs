using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class LocalCoordinateConverter
{
	private readonly double[] _m;

	public LocalCoordinateConfig Config { get; }

	public LocalCoordinateConverter(LocalCoordinateConfig config)
	{
		Config = config ?? throw new ArgumentNullException();
		double num = config.AlphaAngle * (Math.PI / 180.0);
		double num2 = config.BetaAngle * (Math.PI / 180.0);
		double num3 = Math.Sin(num);
		double num4 = Math.Cos(num);
		double num5 = Math.Sin(num2);
		double num6 = Math.Cos(num2);
		_m = new double[9]
		{
			num4 * num6,
			(0.0 - num4) * num5,
			num3,
			num5,
			num6,
			0.0,
			(0.0 - num3) * num6,
			num3 * num5,
			num4
		};
	}

	public Vertex2F3 ToBase(Vertex2F p)
	{
		double x = p.X * _m[0] + p.Y * _m[1];
		double y = p.X * _m[3] + p.Y * _m[4];
		double z = p.X * _m[6] + p.Y * _m[7];
		return new Vertex2F3(x, y, z);
	}

	public Vertex2F3 ToLocal(Vertex2F3 p)
	{
		double x = p.X * _m[0] + p.Y * _m[3] + p.Z * _m[6];
		double y = p.X * _m[1] + p.Y * _m[4] + p.Z * _m[7];
		double z = p.X * _m[2] + p.Y * _m[5] + p.Z * _m[8];
		return new Vertex2F3(x, y, z);
	}

	public Vertex2F3 ZProjectionToLocal(Vertex2F3 v)
	{
		double z = (0.0 - _m[2]) / _m[8] * v.X;
		return new Vertex2F3(v.X, v.Y, z);
	}
}
