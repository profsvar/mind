using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType2IO : IMultiPassWeldingIO
{
	public MultiPassWeldingType Type => MultiPassWeldingType.Type2;

	public bool IsInverted { get; }

	public double Position { get; }

	public MultiPassWeldingType2IO(bool isInverted, double position)
	{
		IsInverted = isInverted;
		Position = position;
	}
}
