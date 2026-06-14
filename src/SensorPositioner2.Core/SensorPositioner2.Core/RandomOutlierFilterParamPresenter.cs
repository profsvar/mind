using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class RandomOutlierFilterParamPresenter : IDisposable
{
	private readonly IRandomOutlierFilterParamUI _view;

	private readonly RandomOutlierFilterParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public RandomOutlierFilterParamPresenter(IRandomOutlierFilterParamUI view, RandomOutlierFilterParam param, IContextInvoker contextInvoker)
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
			_view.FilterSize = _param.FilterSize;
			_view.Radius = _param.Radius;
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
			_view.FilterSize = _param.FilterSize;
			break;
		case 4:
			_view.Radius = _param.Radius;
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
			case "FilterSize":
				_param.FilterSize = _view.FilterSize;
				break;
			case "Radius":
				_param.Radius = _view.Radius;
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
