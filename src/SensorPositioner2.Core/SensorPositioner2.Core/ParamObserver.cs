using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ParamObserver : IDisposable
{
	private readonly JointWithSpaceParam _jointWithSpaceParam;

	private readonly object _locker = new object();

	private bool _haveRange;

	private double _distance;

	private double _width;

	private JointWithSpaceParamObserver _jointWithSpaceParamObserver;

	private JointWithSpaceParamObserver JointWithSpaceParamObserver
	{
		get
		{
			lock (_locker)
			{
				if (!_haveRange)
				{
					return null;
				}
				if (_jointWithSpaceParamObserver == null)
				{
					_jointWithSpaceParamObserver = new JointWithSpaceParamObserver(_jointWithSpaceParam, _distance, _width);
				}
				return _jointWithSpaceParamObserver;
			}
		}
	}

	public ParamObserver()
	{
		_jointWithSpaceParam = Sys.Instance.ParamSource.JointWithSpace;
		_jointWithSpaceParam.ParamChanged += JointWithSpaceParamChanged;
	}

	public void SetSensorRange(double distance, double width)
	{
		if (!DoubleHelper.IsPositive(distance) || !DoubleHelper.IsPositive(width))
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			if (!_haveRange)
			{
				_distance = distance;
				_width = width;
				_haveRange = true;
			}
		}
	}

	private void JointWithSpaceParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 2048)
		{
			JointWithSpaceParamObserver?.OnSensitivityUpdated();
		}
	}

	public void Dispose()
	{
		_jointWithSpaceParam.ParamChanged -= JointWithSpaceParamChanged;
	}
}
