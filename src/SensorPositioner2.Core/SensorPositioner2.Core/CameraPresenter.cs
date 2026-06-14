using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class CameraPresenter : IDisposable
{
	private readonly ICameraUI _view;

	private readonly CameraParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public CameraPresenter(ICameraUI view, CameraParam param, IContextInvoker contextInvoker)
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
			_view.Region = _param.Region;
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void ParamChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		if (e.Key == 8)
		{
			_view.Region = _param.Region;
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView && e.PropertyName == "Region")
		{
			if (CameraParam.ValidateRegion(_view.Region))
			{
				_param.Region = _view.Region;
			}
			else
			{
				_view.Region = _param.Region;
			}
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _eventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
