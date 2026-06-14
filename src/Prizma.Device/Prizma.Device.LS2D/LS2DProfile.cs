using System.Collections.Generic;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public struct LS2DProfile
{
	public struct ExtHeader
	{
		public ushort Exposure { get; }

		public bool IsValid { get; }

		public ExtHeader(ushort exposure)
		{
			Exposure = exposure;
			IsValid = true;
		}
	}

	public List<Vertex2F> Points { get; }

	public List<byte> SignalStrength { get; }

	internal List<Vertex> RawSensor { get; }

	public int Number { get; }

	public int Timestamp { get; }

	public bool? IsCalibrated { get; }

	public ExtHeader ExtendedHeader { get; }

	internal LS2DProfile(List<Vertex2F> points, int number, int timestamp, bool? isCalibrated, List<byte> signalStrength, List<Vertex> rawSensor, ExtHeader extendedHeader)
	{
		Points = points;
		Number = number;
		Timestamp = timestamp;
		IsCalibrated = isCalibrated;
		SignalStrength = signalStrength;
		RawSensor = rawSensor;
		ExtendedHeader = extendedHeader;
	}
}
