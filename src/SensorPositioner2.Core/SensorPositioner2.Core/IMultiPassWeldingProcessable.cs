using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal interface IMultiPassWeldingProcessable
{
	MultiPassWeldingType Type { get; }

	void Process(IMultiPassWeldable multiPassWeldable, ParamSource paramSource, ProcessingState state);
}
