namespace Prizma.Device.LS2D;

public class ReadCalibrationTableCmdResult : CommandResult
{
	public LS2DSensorCalibrationTable CTable { get; }

	internal ReadCalibrationTableCmdResult(LS2DSensorCalibrationTable cTable)
		: base(succeeded: true)
	{
		CTable = cTable;
	}
}
