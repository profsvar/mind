namespace Prizma.Device.LS2D;

public sealed class MotorPCBIdentification : Identification
{
	private readonly string _identity;

	public override string Identity => _identity;

	internal MotorPCBIdentification(Identification ident)
		: base(ident)
	{
		_identity = MessagesLS.Msg.Get(2195, Address);
	}
}
