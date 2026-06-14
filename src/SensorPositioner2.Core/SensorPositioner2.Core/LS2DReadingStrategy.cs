using System;
using System.Threading;
using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal abstract class LS2DReadingStrategy : IReadingStrategy
{
	protected readonly SuperManager _superManager;

	protected readonly object _locker = new object();

	protected bool _isEnabled;

	protected bool _isReading;

	public abstract StrategyType StrategyType { get; }

	public bool IsEnabled
	{
		set
		{
			lock (_locker)
			{
				_isEnabled = value;
				if (_isReading && value)
				{
					StartReading();
				}
			}
		}
	}

	public bool IsReading
	{
		set
		{
			lock (_locker)
			{
				_isReading = value;
				if (_isEnabled)
				{
					if (value)
					{
						StartReading();
					}
					else
					{
						StopReading();
					}
				}
			}
		}
	}

	public LS2DReadingStrategy(SuperManager superManager)
	{
		_superManager = superManager ?? throw new ArgumentNullException();
	}

	public abstract Task Load(CancellationToken cToken);

	public abstract Task Unload();

	protected abstract void StartReading();

	protected abstract void StopReading();
}
