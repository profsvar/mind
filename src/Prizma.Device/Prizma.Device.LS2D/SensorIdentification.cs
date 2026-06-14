using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class SensorIdentification : Identification
{
	private readonly string _identity;

	public decimal NearBorder { get; }

	public decimal Distance { get; }

	public decimal NearWidth { get; }

	public decimal FarWidth { get; }

	public string Description { get; }

	public string Serial { get; }

	public byte Dot { get; }

	public Vertex2F P1 { get; }

	public Vertex2F P2 { get; }

	public Vertex2F P3 { get; }

	public Vertex2F P4 { get; }

	public override string Identity => _identity;

	internal SensorIdentification(SensorIdentificationBuilder builder)
		: base(builder.Ident)
	{
		NearBorder = builder.NearBorder;
		Distance = builder.Distance;
		NearWidth = builder.NearWidth;
		FarWidth = builder.FarWidth;
		Description = builder.Description;
		Serial = builder.Serial;
		Dot = builder.Dot;
		P1 = builder.P1;
		P2 = builder.P2;
		P3 = builder.P3;
		P4 = builder.P4;
		_identity = MessagesLS.Msg.Get(2197, Address, Serial);
	}

	internal static bool TryParse(Identification ident, byte[] rawData, int offset, int count, out SensorIdentification result)
	{
		SensorIdentificationBuilder sensorIdentificationBuilder = new SensorIdentificationBuilder(ident, rawData, offset, count);
		result = (sensorIdentificationBuilder.Success ? new SensorIdentification(sensorIdentificationBuilder) : null);
		return sensorIdentificationBuilder.Success;
	}
}
