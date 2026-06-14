using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointTypeVParamPresenter : IDisposable
{
	private readonly IJointTypeVParamUI _view;

	private readonly JointTypeVParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public JointTypeVParamPresenter(IJointTypeVParamUI view, JointTypeVParam param, IContextInvoker contextInvoker)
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
			_view.MinGroupSize = _param.MinGroupSize;
			_view.Threshold = _param.Threshold;
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			_view.LeftEdgeGap = _param.LeftEdgeGap;
			_view.RightEdgeGap = _param.RightEdgeGap;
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
			_view.MinGroupSize = _param.MinGroupSize;
			break;
		case 8:
			_view.Threshold = _param.Threshold;
			break;
		case 16:
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			break;
		case 32:
			_view.LeftEdgeGap = _param.LeftEdgeGap;
			break;
		case 64:
			_view.RightEdgeGap = _param.RightEdgeGap;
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
			case "MinGroupSize":
				_param.MinGroupSize = _view.MinGroupSize;
				break;
			case "Threshold":
				_param.Threshold = _view.Threshold;
				break;
			case "WeldingTorchGap":
				_param.WeldingTorchGap = _view.WeldingTorchGap;
				break;
			case "LeftEdgeGap":
				_param.LeftEdgeGap = _view.LeftEdgeGap;
				break;
			case "RightEdgeGap":
				_param.RightEdgeGap = _view.RightEdgeGap;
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
