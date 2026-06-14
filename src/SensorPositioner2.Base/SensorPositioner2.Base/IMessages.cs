using System.Diagnostics;

namespace SensorPositioner2.Base;

public interface IMessages
{
	string ErrorCaption { get; }

	string ConfirmationCaption { get; }

	string OpenFileDialogCaption { get; }

	string NoValueType1 { get; }

	string NoValueType2 { get; }

	string GetSourceLevelName(SourceLevels val);
}
