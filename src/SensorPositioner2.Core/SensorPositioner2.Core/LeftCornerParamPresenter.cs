using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LeftCornerParamPresenter : IDisposable
{
	private readonly ILeftCornerParamUI _view;

	private readonly LeftCornerParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public LeftCornerParamPresenter(ILeftCornerParamUI view, LeftCornerParam param, IContextInvoker contextInvoker)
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
			_view.MinWidth = _param.MinWidth;
			_view.LocationType = _param.LocationType;
			_view.FallbackHeightEnabled = _param.FallbackHeightEnabled;
			_view.NumOfPointsToAverageOut = _param.NumOfPointsToAverageOut;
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
		case 8:
			_view.MinGroupSize = _param.MinGroupSize;
			break;
		case 4:
			_view.Threshold = _param.Threshold;
			break;
		case 16:
			_view.MinWidth = _param.MinWidth;
			break;
		case 32:
			_view.LocationType = _param.LocationType;
			break;
		case 64:
			_view.FallbackHeightEnabled = _param.FallbackHeightEnabled;
			break;
		case 128:
			_view.NumOfPointsToAverageOut = _param.NumOfPointsToAverageOut;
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
			case "MinWidth":
				_param.MinWidth = _view.MinWidth;
				break;
			case "LocationType":
				_param.LocationType = _view.LocationType;
				break;
			case "FallbackHeightEnabled":
				_param.FallbackHeightEnabled = _view.FallbackHeightEnabled;
				break;
			case "NumOfPointsToAverageOut":
				_param.NumOfPointsToAverageOut = _view.NumOfPointsToAverageOut;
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
