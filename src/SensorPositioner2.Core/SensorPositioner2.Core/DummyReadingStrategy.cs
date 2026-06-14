using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class DummyReadingStrategy : IReadingStrategy
{
	public StrategyType StrategyType => StrategyType.Dummy;

	public bool IsEnabled
	{
		set
		{
		}
	}

	public bool IsReading
	{
		set
		{
		}
	}

	public Task Load(CancellationToken cToken)
	{
		return AsyncHelper.TaskCompletedTrue;
	}

	public Task Unload()
	{
		return AsyncHelper.TaskCompletedTrue;
	}
}
