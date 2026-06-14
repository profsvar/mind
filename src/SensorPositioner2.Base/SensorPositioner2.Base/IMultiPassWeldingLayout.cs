namespace SensorPositioner2.Base;

public interface IMultiPassWeldingLayout
{
	int Count { get; }

	int[] GetLayout(int count);

	int GetPosition(int index, int count);
}
