using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithoutSpacePresenter : IDisposable
{
	private readonly IJointWithoutSpaceUI _view;

	private bool _initialized;

	public Result Result
	{
		set
		{
			if (value.AlgoIOs[value.MainAlgoIndex] is AlgoType4IO algoType4IO)
			{
				_view.SetPosition(algoType4IO.Point.Y);
			}
		}
	}

	public JointWithoutSpacePresenter(IJointWithoutSpaceUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.SetPosition(double.NaN);
			_initialized = true;
		}
	}

	public void Dispose()
	{
	}
}
