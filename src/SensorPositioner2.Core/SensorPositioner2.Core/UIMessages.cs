using System.Collections.Generic;
using System.Diagnostics;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class UIMessages : IMessages
{
	private readonly Dictionary<SourceLevels, string> _sourceLevelsDict;

	public string ErrorCaption { get; }

	public string ConfirmationCaption { get; }

	public string OpenFileDialogCaption { get; }

	public string NoValueType1 { get; }

	public string NoValueType2 { get; }

	public UIMessages()
	{
		Messages msg = MessagesSP.Msg;
		ErrorCaption = msg.Get(0);
		ConfirmationCaption = msg.Get(1);
		NoValueType1 = msg.Get(103);
		NoValueType2 = msg.Get(104);
		OpenFileDialogCaption = msg.Get(105);
		_sourceLevelsDict = new Dictionary<SourceLevels, string>
		{
			[SourceLevels.Off] = msg.Get(110),
			[SourceLevels.Error] = msg.Get(111),
			[SourceLevels.Warning] = msg.Get(112),
			[SourceLevels.Information] = msg.Get(113),
			[SourceLevels.Verbose] = msg.Get(114),
			[SourceLevels.All] = msg.Get(115)
		};
	}

	public string GetSourceLevelName(SourceLevels val)
	{
		if (!_sourceLevelsDict.TryGetValue(val, out var value))
		{
			return string.Empty;
		}
		return value;
	}
}
