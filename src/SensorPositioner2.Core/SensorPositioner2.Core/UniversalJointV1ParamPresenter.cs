using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class UniversalJointV1ParamPresenter : IDisposable
{
	private readonly IUniversalJointV1ParamUI _view;

	private readonly UniversalJointV1Param _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public UniversalJointV1ParamPresenter(IUniversalJointV1ParamUI view, UniversalJointV1Param param, IContextInvoker contextInvoker)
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
			_view.LowFilterSize = _param.LowFilterSize;
			_view.HighFilterSize = _param.HighFilterSize;
			_view.Sensitivity = _param.Sensitivity;
			_view.ChamferMaxSize = _param.ChamferMaxSize;
			_view.MinInterval = _param.MinGap;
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
			_view.LowFilterSize = _param.LowFilterSize;
			break;
		case 2:
			_view.HighFilterSize = _param.HighFilterSize;
			break;
		case 4:
			_view.Sensitivity = _param.Sensitivity;
			break;
		case 8:
			_view.ChamferMaxSize = _param.ChamferMaxSize;
			break;
		case 16:
			_view.MinInterval = _param.MinGap;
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
		switch (e.PropertyName)
		{
		case "LowFilterSize":
			if (UniversalJointV1Param.ValidateFilterSize(_view.LowFilterSize))
			{
				_param.LowFilterSize = _view.LowFilterSize;
			}
			else
			{
				_view.LowFilterSize = _param.LowFilterSize;
			}
			break;
		case "HighFilterSize":
			if (UniversalJointV1Param.ValidateFilterSize(_view.HighFilterSize))
			{
				_param.HighFilterSize = _view.HighFilterSize;
			}
			else
			{
				_view.HighFilterSize = _param.HighFilterSize;
			}
			break;
		case "Sensitivity":
			_param.Sensitivity = _view.Sensitivity;
			break;
		case "ChamferMaxSize":
			_param.ChamferMaxSize = _view.ChamferMaxSize;
			break;
		case "MinInterval":
			_param.MinGap = _view.MinInterval;
			break;
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _eventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
