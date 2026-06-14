using System;
using System.Net;
using System.Net.Sockets;

namespace Prizma.Base;

public static class NetHelper
{
	public static IPEndPoint IPEndPointCopy(IPEndPoint input)
	{
		if (input == null)
		{
			return null;
		}
		IPAddress iPAddress = IPAddressCopy(input.Address);
		if (iPAddress != null)
		{
			return new IPEndPoint(iPAddress, input.Port);
		}
		return new IPEndPoint(IPAddress.Loopback, input.Port)
		{
			Address = null
		};
	}

	public static IPAddress IPAddressCopy(IPAddress ipAddress)
	{
		if (ipAddress == null)
		{
			return null;
		}
		if (ipAddress.AddressFamily == AddressFamily.InterNetwork)
		{
			return new IPAddress(ipAddress.GetAddressBytes());
		}
		if (ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
		{
			return new IPAddress(ipAddress.GetAddressBytes(), ipAddress.ScopeId);
		}
		throw new NotImplementedException();
	}

	public static bool TryParseIPv4Address(string input, out IPAddress ipAddress)
	{
		if (!IPAddress.TryParse(input, out ipAddress))
		{
			return false;
		}
		if (ipAddress.AddressFamily != AddressFamily.InterNetwork)
		{
			return false;
		}
		int num = 0;
		int num2 = input.IndexOf('.', 0);
		checked
		{
			while (num2 >= 0 && num < 3)
			{
				num++;
				num2++;
				num2 = input.IndexOf('.', num2);
			}
			if (num == 3)
			{
				return num2 < 0;
			}
			return false;
		}
	}

	public static bool TryParseIPv4Address(string input, out uint ipAddress)
	{
		if (TryParseIPv4Address(input, out IPAddress ipAddress2) && ipAddress2.AddressFamily == AddressFamily.InterNetwork)
		{
			ipAddress = ToUIntAddress(ipAddress2);
			return true;
		}
		ipAddress = 0u;
		return false;
	}

	public static bool TryParseIPv4EndPoint(string input, out IPEndPoint ipEndPoint)
	{
		return TryParseIPv4EndPoint(input, -1, out ipEndPoint);
	}

	public static bool TryParseIPv4EndPoint(string input, int defaultPort, out IPEndPoint ipEndPoint)
	{
		ipEndPoint = null;
		if (input == null)
		{
			return false;
		}
		int num = input.IndexOf(':');
		if (!TryParseIPv4Address((num < 0) ? input : input.Substring(0, num), out IPAddress ipAddress))
		{
			return false;
		}
		int result = defaultPort;
		if (num >= 0 && !int.TryParse(input.Substring(checked(num + 1)), out result))
		{
			return false;
		}
		if (!IPPortValid(result))
		{
			return false;
		}
		ipEndPoint = new IPEndPoint(ipAddress, result);
		return true;
	}

	public static string IPv4AddressToString(uint input)
	{
		checked
		{
			int num = (int)((input >> 24) & 0xFFu);
			int num2 = (int)((input >> 16) & 0xFFu);
			int num3 = (int)((input >> 8) & 0xFFu);
			int num4 = (int)(input & 0xFFu);
			return $"{num}.{num2}.{num3}.{num4}";
		}
	}

	public static bool IPPortValid(int port)
	{
		if (port >= 0)
		{
			return port <= 65535;
		}
		return false;
	}

	public static IPAddress ToIPv4Address(uint ip)
	{
		ip = new FourByteConverter(ip).Reverse().UIntValue;
		return new IPAddress(ip);
	}

	public static uint ToUIntAddress(IPAddress address)
	{
		if (address == null)
		{
			throw new ArgumentNullException();
		}
		if (address.AddressFamily != AddressFamily.InterNetwork)
		{
			throw new ArgumentException();
		}
		return new FourByteConverter(address.GetAddressBytes(), 0).Reverse().UIntValue;
	}
}
