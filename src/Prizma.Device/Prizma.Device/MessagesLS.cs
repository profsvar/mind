using System.Threading;
using Prizma.Base;

namespace Prizma.Device;

internal class MessagesLS
{
	public static readonly Messages Msg = getMessagesByCurrentUICulture();

	private static Messages getMessagesByCurrentUICulture()
	{
		if (Thread.CurrentThread.CurrentUICulture.Name == "ru-RU")
		{
			return new MessagesLS_ru_RU();
		}
		return new MessagesLS_en_US();
	}
}
