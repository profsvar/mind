using System.Collections.Generic;

namespace Prizma.Base;

public abstract class Messages_en_US : Messages
{
	private readonly Dictionary<int, string> _messages_en_US = new Dictionary<int, string>
	{
		{ 0, "Error" },
		{ 1, "Confirmation" },
		{ 2, "Information" },
		{ 3, "The application terminated abnormally." },
		{ 4, "Failed to read from setting file. Check the configuration file." },
		{ 5, "Failed to write to settings file." },
		{ 6, "Really close the application?" }
	};

	protected override Dictionary<int, string> _messages => _messages_en_US;

	protected override string _errCaption => _messages_en_US[0];

	protected override string _infoCaption => _messages_en_US[2];

	protected override string _noMessage => "The message with code {0} is missing.";
}
