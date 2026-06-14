using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LinearRegressionParamPresenter : IDisposable
{
	private readonly ILinearRegressionParamUI _view;

	private readonly LinearRegressionParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public LinearRegressionParamPresenter(ILinearRegressionParamUI view, LinearRegressionParam param, IContextInvoker contextInvoker)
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
			_view.WindowXSize = _param.WindowXSize;
			_view.WindowYSize = _param.WindowYSize;
			_view.MinValidPercent = _param.MinValidPercent;
			_view.AxisType = _param.AxisType;
			_view.UseExternalCoordinates = _param.UseExternalCoordinates;
			_view.AutoDisableDelay = _param.AutoDisableDelay;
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
			_view.WindowXSize = _param.WindowXSize;
			break;
		case 4:
			_view.WindowYSize = _param.WindowYSize;
			break;
		case 32:
			_view.MinValidPercent = _param.MinValidPercent;
			break;
		case 8:
			_view.AxisType = _param.AxisType;
			break;
		case 16:
			_view.UseExternalCoordinates = _param.UseExternalCoordinates;
			break;
		case 64:
			_view.AutoDisableDelay = _param.AutoDisableDelay;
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
			case "WindowXSize":
				_param.WindowXSize = _view.WindowXSize;
				break;
			case "WindowYSize":
				_param.WindowYSize = _view.WindowYSize;
				break;
			case "MinValidPercent":
				_param.MinValidPercent = _view.MinValidPercent;
				break;
			case "AxisType":
				_param.AxisType = _view.AxisType;
				break;
			case "UseExternalCoordinates":
				_param.UseExternalCoordinates = _view.UseExternalCoordinates;
				break;
			case "AutoDisableDelay":
				_param.AutoDisableDelay = _view.AutoDisableDelay;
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
