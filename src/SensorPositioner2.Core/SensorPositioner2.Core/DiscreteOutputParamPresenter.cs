using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DiscreteOutputParamPresenter : IDisposable
{
	private readonly IDiscreteOutputParamUI _view;

	private readonly DiscreteOutputParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public DiscreteOutputParamPresenter(IDiscreteOutputParamUI view, DiscreteOutputParam param, IContextInvoker contextInvoker)
	{
		if (view == null || param == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_param = param;
		_eventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		param.ParamChanged += _eventHandler.Invoke;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.IsEnabled = _param.IsEnabled;
			_view.WindowX = _param.WindowX;
			_view.WindowY = _param.WindowY;
			_view.AntiHysteresis = _param.AntiHysteresis;
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void ParamChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		switch (e.Key)
		{
		case 1:
			_view.IsEnabled = _param.IsEnabled;
			break;
		case 8:
			_view.WindowX = _param.WindowX;
			break;
		case 16:
			_view.WindowY = _param.WindowY;
			break;
		case 32:
			_view.AntiHysteresis = _param.AntiHysteresis;
			break;
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView)
		{
			switch (e.PropertyName)
			{
			case "IsEnabled":
				_param.ChangeState(_view.IsEnabled, isAutoMode: false);
				break;
			case "WindowX":
				_param.WindowX = _view.WindowX;
				break;
			case "WindowY":
				_param.WindowY = _view.WindowY;
				break;
			case "AntiHysteresis":
				_param.AntiHysteresis = _view.AntiHysteresis;
				break;
			}
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _eventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
