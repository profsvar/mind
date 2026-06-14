using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class GeneralParamPresenter : IDisposable
{
	private readonly IGeneralParamUI _view;

	private readonly GeneralParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public GeneralParamPresenter(IGeneralParamUI view, GeneralParam param, IContextInvoker contextInvoker)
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
			_view.ManageExposure = _param.ManageExposure;
			_view.Exposure = _param.Exposure;
			_view.AutomaticExposure = _param.AutomaticExposure;
			_view.Speed = _param.Speed;
			_view.UseExternalPositionAlongTheWeld = _param.UseExternalPositionAlongTheWeld;
			_view.HeightStepLimit = _param.HeightStepLimit;
			_view.WidthStepLimit = _param.WidthStepLimit;
			_view.WeldingWireDiameter = _param.WeldingWireDiameter;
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
			_view.ManageExposure = _param.ManageExposure;
			break;
		case 2:
			_view.Exposure = _param.Exposure;
			break;
		case 4:
			_view.AutomaticExposure = _param.AutomaticExposure;
			break;
		case 8:
			_view.Speed = _param.Speed;
			break;
		case 16:
			_view.UseExternalPositionAlongTheWeld = _param.UseExternalPositionAlongTheWeld;
			break;
		case 32:
			_view.HeightStepLimit = _param.HeightStepLimit;
			break;
		case 64:
			_view.WidthStepLimit = _param.WidthStepLimit;
			break;
		case 128:
			_view.WeldingWireDiameter = _param.WeldingWireDiameter;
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
			case "ManageExposure":
				_param.ManageExposure = _view.ManageExposure;
				break;
			case "Exposure":
				_param.Exposure = _view.Exposure;
				break;
			case "AutomaticExposure":
				_param.AutomaticExposure = _view.AutomaticExposure;
				break;
			case "Speed":
				_param.Speed = _view.Speed;
				break;
			case "UseExternalPositionAlongTheWeld":
				_param.UseExternalPositionAlongTheWeld = _view.UseExternalPositionAlongTheWeld;
				break;
			case "HeightStepLimit":
				_param.HeightStepLimit = _view.HeightStepLimit;
				break;
			case "WidthStepLimit":
				_param.WidthStepLimit = _view.WidthStepLimit;
				break;
			case "WeldingWireDiameter":
				_param.WeldingWireDiameter = _view.WeldingWireDiameter;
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
