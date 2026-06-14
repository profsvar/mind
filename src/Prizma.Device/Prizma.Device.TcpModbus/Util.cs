namespace Prizma.Device.TcpModbus;

internal static class Util
{
	public static int BytesPerBits(int bits)
	{
		int num = bits >> 3;
		if (((uint)bits & 7u) != 0)
		{
			return checked(num + 1);
		}
		return num;
	}
}
