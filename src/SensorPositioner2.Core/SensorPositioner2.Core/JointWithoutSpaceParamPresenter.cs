using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithoutSpaceParamPresenter : IDisposable
{
	private readonly IJointWithoutSpaceParamUI _view;

	private readonly JointWithoutSpaceParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public JointWithoutSpaceParamPresenter(IJointWithoutSpaceParamUI view, JointWithoutSpaceParam param, IContextInvoker contextInvoker)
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
			_view.MaxLineWidth = _param.MaxLineWidth;
			_view.LineIntensity = _param.LineIntensity;
			_view.LineType = _param.LineType;
			_view.LineOrientation = _param.LineOrientation;
			_view.FitLineTolerance = _param.FitLineTolerance;
			_view.FitLinePercent = _param.FitLinePercent;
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
		case 2:
			_view.MaxLineWidth = _param.MaxLineWidth;
			break;
		case 4:
			_view.LineIntensity = _param.LineIntensity;
			break;
		case 1:
			_view.LineType = _param.LineType;
			break;
		case 32:
			_view.LineOrientation = _param.LineOrientation;
			break;
		case 64:
			_view.FitLineTolerance = _param.FitLineTolerance;
			break;
		case 128:
			_view.FitLinePercent = _param.FitLinePercent;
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
			case "MaxLineWidth":
				_param.MaxLineWidth = _view.MaxLineWidth;
				break;
			case "LineIntensity":
				_param.LineIntensity = _view.LineIntensity;
				break;
			case "LineType":
				_param.LineType = _view.LineType;
				break;
			case "LineOrientation":
				_param.LineOrientation = _view.LineOrientation;
				break;
			case "FitLineTolerance":
				_param.FitLineTolerance = _view.FitLineTolerance;
				break;
			case "FitLinePercent":
				_param.FitLinePercent = _view.FitLinePercent;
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
