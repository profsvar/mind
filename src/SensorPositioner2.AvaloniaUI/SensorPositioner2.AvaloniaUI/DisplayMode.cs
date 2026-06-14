namespace SensorPositioner2.AvaloniaUI;

public enum DisplayMode
{
	Main = 1,
	PreprocessingParams = 2,
	AlgorithmParams = 4,
	PostprocessingParams = 8,
	ActionParams = 16,
	GeneralParams = 32,
	MainAny = 63,
	Trace = 64
}
