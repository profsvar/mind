using System;
using System.Threading;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class MessagesSP
{
	private static Messages _msg = new MessagesSP_en_US();

	private static int _isLocked = 0;

	public static Messages Msg
	{
		get
		{
			return _msg;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (IsLocked)
			{
				throw new InvalidOperationException();
			}
			_msg = value;
		}
	}

	public static bool IsLocked => Interlocked.CompareExchange(ref _isLocked, 1, 1) == 1;

	public static void Lock()
	{
		Interlocked.CompareExchange(ref _isLocked, 1, 0);
	}
}
