using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class CornerJointParamPresenter : IDisposable
{
	private readonly ICornerJointParamUI _view;

	private readonly CornerJointParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public CornerJointParamPresenter(ICornerJointParamUI view, CornerJointParam param, IContextInvoker contextInvoker)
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
			_view.SegmentSize = _param.SegmentSize;
			_view.SegmentThreshold = _param.SegmentThreshold;
			_view.AngleTolerance = _param.AngleTolerance;
			_view.NominalAngle = _param.NominalAngle;
			_view.LeftBaseLineGap = _param.LeftBaseLineGap;
			_view.RightBaseLineGap = _param.RightBaseLineGap;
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
			_view.SegmentSize = _param.SegmentSize;
			break;
		case 2:
			_view.SegmentThreshold = _param.SegmentThreshold;
			break;
		case 4:
			_view.AngleTolerance = _param.AngleTolerance;
			break;
		case 8:
			_view.NominalAngle = _param.NominalAngle;
			break;
		case 16:
			_view.LeftBaseLineGap = _param.LeftBaseLineGap;
			break;
		case 32:
			_view.RightBaseLineGap = _param.RightBaseLineGap;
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
			case "SegmentSize":
				_param.SegmentSize = _view.SegmentSize;
				break;
			case "SegmentThreshold":
				_param.SegmentThreshold = _view.SegmentThreshold;
				break;
			case "AngleTolerance":
				_param.AngleTolerance = _view.AngleTolerance;
				break;
			case "NominalAngle":
				_param.NominalAngle = _view.NominalAngle;
				break;
			case "LeftBaseLineGap":
				_param.LeftBaseLineGap = _view.LeftBaseLineGap;
				break;
			case "RightBaseLineGap":
				_param.RightBaseLineGap = _view.RightBaseLineGap;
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
