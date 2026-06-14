using System;

namespace Prizma.Device.LS2D;

public class Identification
{
	public virtual string Address { get; }

	public virtual int Type { get; }

	public virtual string Firmware { get; }

	public virtual string Identity { get; }

	internal Identification(string address, int type, string firmware)
	{
		Address = address;
		Type = type;
		Firmware = firmware ?? string.Empty;
		Identity = MessagesLS.Msg.Get(2199, address);
	}

	internal Identification(Identification otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		Address = otherInstance.Address;
		Type = otherInstance.Type;
		Firmware = otherInstance.Firmware;
		Identity = otherInstance.Identity;
	}
}
