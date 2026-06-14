using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class WidthFilterParamPresenter : IDisposable
{
	private readonly IWidthFilterParamUI _view;

	private readonly WidthFilterParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public WidthFilterParamPresenter(IWidthFilterParamUI view, WidthFilterParam param, IContextInvoker contextInvoker)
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
			_view.MinY = _param.MinY;
			_view.MaxY = _param.MaxY;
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
		case 2:
			_view.MinY = _param.MinY;
			break;
		case 4:
			_view.MaxY = _param.MaxY;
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
				_param.IsEnabled = _view.IsEnabled;
				break;
			case "MinY":
				_param.MinY = _view.MinY;
				break;
			case "MaxY":
				_param.MaxY = _view.MaxY;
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
