using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType1IO : IMultiPassWeldingIO
{
	public MultiPassWeldingType Type => MultiPassWeldingType.Type1;

	public bool IsInverted { get; }

	public int RowCount { get; }

	public int RowPosition { get; }

	public double Position
	{
		get
		{
			if (RowPosition > RowCount || RowPosition == 0)
			{
				return double.NaN;
			}
			if (RowCount == 1)
			{
				return 0.5;
			}
			return ((double)RowPosition - 1.0) / (double)checked(RowCount - 1);
		}
	}

	public MultiPassWeldingType1IO(bool isInverted, int rowCount, int rowPosition)
	{
		IsInverted = isInverted;
		RowCount = rowCount;
		RowPosition = rowPosition;
	}
}
