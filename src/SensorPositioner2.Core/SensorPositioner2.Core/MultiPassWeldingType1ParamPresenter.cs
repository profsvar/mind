using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType1ParamPresenter : IDisposable
{
	private readonly IMultiPassWeldingType1ParamUI _view;

	private readonly MultiPassWeldingType1Param _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public MultiPassWeldingType1ParamPresenter(IMultiPassWeldingType1ParamUI view, MultiPassWeldingType1Param param, IContextInvoker contextInvoker)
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
			_view.RowCount = _param.RowCount;
			_view.RowPosition = _param.RowPosition;
			_view.Step = _param.Step;
			_view.RootPassages = _param.RootPassages;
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
			_view.RowCount = _param.RowCount;
			break;
		case 4:
			_view.RowPosition = _param.RowPosition;
			break;
		case 8:
			_view.Step = _param.Step;
			break;
		case 16:
			_view.RootPassages = _param.RootPassages;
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
			case "RowCount":
				_param.RowCount = _view.RowCount;
				break;
			case "RowPosition":
				_param.RowPosition = _view.RowPosition;
				break;
			case "Step":
				_param.Step = _view.Step;
				break;
			case "RootPassages":
				_param.RootPassages = _view.RootPassages;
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
