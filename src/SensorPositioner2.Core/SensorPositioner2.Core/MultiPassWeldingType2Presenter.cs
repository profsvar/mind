using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType2Presenter : IDisposable
{
	private readonly IMultiPassWeldingType2UI _view;

	private readonly MultiPassWeldingType2Param _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public MultiPassWeldingType2Presenter(IMultiPassWeldingType2UI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_param = Sys.Instance.ParamSource.MultiPassWeldingType2;
		_paramEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		_param.ParamChanged += _paramEventHandler.Invoke;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.Position = _param.Position;
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void ParamChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		if (e.Key == 2)
		{
			_view.Position = _param.Position;
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView && e.PropertyName == "Position")
		{
			_param.Position = _view.Position;
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _paramEventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
