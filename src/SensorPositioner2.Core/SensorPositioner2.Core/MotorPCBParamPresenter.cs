using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MotorPCBParamPresenter : IDisposable
{
	private readonly IMotorPCBParamUI _view;

	private readonly MotorPCBParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public MotorPCBParamPresenter(IMotorPCBParamUI view, MotorPCBParam param, IContextInvoker contextInvoker)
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
			_view.DriveVertically = _param.DriveVertically;
			_view.DriveHorizontally = _param.DriveHorizontally;
			_view.XDriveThreshold = _param.XDriveThreshold;
			_view.YDriveThreshold = _param.YDriveThreshold;
			_view.DelayGap = _param.DelayGap;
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
		case 4:
			_view.DriveVertically = _param.DriveVertically;
			break;
		case 8:
			_view.DriveHorizontally = _param.DriveHorizontally;
			break;
		case 16:
			_view.XDriveThreshold = _param.XDriveThreshold;
			break;
		case 32:
			_view.YDriveThreshold = _param.YDriveThreshold;
			break;
		case 64:
			_view.DelayGap = _param.DelayGap;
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
			case "DriveVertically":
				_param.DriveVertically = _view.DriveVertically;
				break;
			case "DriveHorizontally":
				_param.DriveHorizontally = _view.DriveHorizontally;
				break;
			case "XDriveThreshold":
				_param.XDriveThreshold = _view.XDriveThreshold;
				break;
			case "YDriveThreshold":
				_param.YDriveThreshold = _view.YDriveThreshold;
				break;
			case "DelayGap":
				_param.DelayGap = _view.DelayGap;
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
