using System;

namespace SensorPositioner2.Core;

internal static class Converters
{
	public static string TimespanToString(TimeSpan? val)
	{
		if (!val.HasValue)
		{
			return MessagesSP.Msg.Get(106);
		}
		TimeSpan timeSpan = val.Value;
		if (timeSpan.Days > 0)
		{
			timeSpan = new TimeSpan(23, 59, 59);
		}
		if (timeSpan.Hours > 0)
		{
			return timeSpan.ToString("dd\\:mm\\:ss");
		}
		return timeSpan.ToString("mm\\:ss");
	}
}
