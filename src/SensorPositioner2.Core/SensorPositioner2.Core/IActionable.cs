using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal interface IActionable
{
	ActionType Type { get; }

	void Init();

	void Action(Result result);
}
