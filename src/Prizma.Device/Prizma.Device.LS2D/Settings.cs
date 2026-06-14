using System;
using System.Net;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public class Settings
{
	protected static readonly uint _netmask = 4294967040u;

	protected readonly uint _ip;

	protected readonly byte[] _mac;

	public virtual SettingsType Type { get; }

	public virtual IPAddress IP => NetHelper.ToIPv4Address(_ip);

	public virtual byte[] Mac => ArrayHelper.ArrayCopy(_mac);

	public virtual IPAddress Netmask => NetHelper.ToIPv4Address(_netmask);

	internal Settings(SettingsType type, uint ip, byte[] mac)
	{
		if (mac == null)
		{
			throw new ArgumentNullException();
		}
		if (mac.Length != 6)
		{
			throw new ArgumentException();
		}
		Type = type;
		_ip = ip;
		_mac = mac;
	}

	internal Settings(Settings otherInstance)
	{
		if (otherInstance == null)
		{
			throw new ArgumentNullException();
		}
		_ip = otherInstance._ip;
		_mac = otherInstance._mac;
		Type = otherInstance.Type;
	}
}
