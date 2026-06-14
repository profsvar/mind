using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ProfileSmootherParamPresenter : IDisposable
{
	private readonly IProfileSmootherParamUI _view;

	private readonly ProfileSmootherParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public ProfileSmootherParamPresenter(IProfileSmootherParamUI view, ProfileSmootherParam param, IContextInvoker contextInvoker)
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
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_ignoreView)
		{
			return;
		}
		string propertyName = e.PropertyName;
		if (!(propertyName == "IsEnabled"))
		{
			if (propertyName == "FilterSize")
			{
				if (ProfileSmootherParam.ValidateFilterSize(_view.FilterSize))
				{
					_param.FilterSize = _view.FilterSize;
				}
				else
				{
					_view.FilterSize = _param.FilterSize;
				}
			}
		}
		else
		{
			_param.IsEnabled = _view.IsEnabled;
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _eventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
