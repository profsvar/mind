using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithSpacePresenter : IDisposable
{
	private readonly IJointWithSpaceUI _view;

	private readonly JointWithSpaceParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public JointWithSpacePresenter(IJointWithSpaceUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		JointWithSpaceParam jointWithSpaceParam = (_param = Sys.Instance.ParamSource.JointWithSpace);
		_eventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		jointWithSpaceParam.ParamChanged += _eventHandler.Invoke;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.Sensitivity = GetViewSensitivity(_param.Sensitivity);
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void ParamChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		if (e.Key == 2048)
		{
			_view.Sensitivity = GetViewSensitivity(_param.Sensitivity);
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView && e.PropertyName == "Sensitivity")
		{
			_param.Sensitivity = (double)_view.Sensitivity / 100.0;
		}
	}

	private static int GetViewSensitivity(double val)
	{
		return checked((int)Math.Round(val * 100.0));
	}

	public void Dispose()
	{
		_param.ParamChanged -= _eventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
