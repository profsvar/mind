using System.Collections.Generic;

namespace Prizma.Base;

public abstract class Messages_ru_RU : Messages
{
	private readonly Dictionary<int, string> _messages_ru_RU = new Dictionary<int, string>
	{
		{ 0, "Ошибка" },
		{ 1, "Подтверждение" },
		{ 2, "Информация" },
		{ 3, "Приложение аварийно завершено." },
		{ 4, "Ошибка чтения настроек. Проверьте файл конфигурации." },
		{ 5, "Ошибка сохранения настроек." },
		{ 6, "Действительно закрыть приложение?" }
	};

	protected override Dictionary<int, string> _messages => _messages_ru_RU;

	protected override string _errCaption => _messages_ru_RU[0];

	protected override string _infoCaption => _messages_ru_RU[2];

	protected override string _noMessage => "Не задано сообщение с кодом {0}.";
}
