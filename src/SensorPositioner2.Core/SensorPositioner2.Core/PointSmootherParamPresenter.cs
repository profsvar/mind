using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class PointSmootherParamPresenter : IDisposable
{
	private readonly IPointSmootherParamUI _view;

	private readonly PointSmootherParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public PointSmootherParamPresenter(IPointSmootherParamUI view, PointSmootherParam param, IContextInvoker contextInvoker)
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
			_view.SmoothFilterSize = _param.SmoothFilterSize;
			_view.MedianFilterHalfSize = _param.MedianFilterHalfSize;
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
			_view.SmoothFilterSize = _param.SmoothFilterSize;
			break;
		case 4:
			_view.MedianFilterHalfSize = _param.MedianFilterHalfSize;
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
			case "SmoothFilterSize":
				_param.SmoothFilterSize = _view.SmoothFilterSize;
				break;
			case "MedianFilterHalfSize":
				_param.MedianFilterHalfSize = _view.MedianFilterHalfSize;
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
