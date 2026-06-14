using System.Threading;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal interface IReadingStrategy
{
	StrategyType StrategyType { get; }

	bool IsEnabled { set; }

	bool IsReading { set; }

	Task Load(CancellationToken cToken);

	Task Unload();
}
