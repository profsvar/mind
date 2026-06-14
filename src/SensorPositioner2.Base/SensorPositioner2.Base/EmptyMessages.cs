using System.Diagnostics;

namespace SensorPositioner2.Base;

public sealed class EmptyMessages : IMessages
{
	public string ErrorCaption => string.Empty;

	public string ConfirmationCaption => string.Empty;

	public string OpenFileDialogCaption => string.Empty;

	public string NoValueType1 => string.Empty;

	public string NoValueType2 => string.Empty;

	public string GetSourceLevelName(SourceLevels val)
	{
		return string.Empty;
	}
}
