using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ReplayModePresenter : IDisposable
{
	private readonly IReplayModeUI _view;

	private bool _initialized;

	public ReplayModePresenter(IReplayModeUI view)
	{
		_view = view ?? throw new ArgumentNullException();
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.StartCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.IsReplayModeRequested = true;
			});
			_initialized = true;
		}
	}

	public void Dispose()
	{
		_view.StartCommand = null;
	}
}
