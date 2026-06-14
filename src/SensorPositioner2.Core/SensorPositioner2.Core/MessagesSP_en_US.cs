using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class MessagesSP_en_US : Messages_en_US
{
	private Dictionary<int, string> _messagesSP_en_US = new Dictionary<int, string>
	{
		{ 100, "Software version: {0}" },
		{ 101, "VIZIon" },
		{ 102, " - DEMO - mode" },
		{ 103, "- - -" },
		{ 104, "(- - -)" },
		{ 105, "Open file" },
		{ 106, "--:--" },
		{ 110, "Off" },
		{ 111, "Error" },
		{ 112, "Warning" },
		{ 113, "Information" },
		{ 114, "Verbose" },
		{ 115, "All" },
		{ 120, "Clean exit on signal." },
		{ 200, "Failed to load from settings file. Some parameters may got the default value." },
		{ 201, "Failed to write to settings file." },
		{ 202, "License manager initialization finished with an error: '{0}'." },
		{ 203, "License for the sensor '{0}' is not found." },
		{ 204, "Changing password finished with an error." },
		{ 209, "Processing file '{0}' finished with an error: '{1}.'" },
		{ 210, "File name generation for profile recording finished with an error." },
		{ 211, "File creation ('{0}') finished with an error: '{1}'." },
		{ 212, "Writing to file '{0}' finished with an error: '{1}'." },
		{ 213, "Error: detected device is not a sensor." },
		{ 214, "Error: detected device is not a motor PCB." },
		{ 300, "GPIO {0}: initialization finished with an error: '{1}'." },
		{ 301, "GPIO {0}: opening pin '{1}' finished with an error: '{2}'." },
		{ 302, "GPIO {0}: reading pin '{1}' finished with an error: '{2}'." },
		{ 303, "GPIO {0}: writing pin '{1}' finished with an error: '{2}'." },
		{ 320, "GPIO: list of activated functions: {0}." }
	};

	protected override Dictionary<int, string> _messagesUser => _messagesSP_en_US;
}
