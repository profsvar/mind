namespace SensorPositioner2.Base;

public interface IMultiPassWeldingAutoState
{
	IMultiPassWeldingLayout Layout { get; }

	int CurrentLevel { get; }

	int SequentialPosition { get; }

	int RowCount { get; }

	double Width { get; }

	double Step { get; }
}
