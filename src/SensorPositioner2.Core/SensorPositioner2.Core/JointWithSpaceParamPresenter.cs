using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithSpaceParamPresenter : IDisposable
{
	private readonly IJointWithSpaceParamUI _view;

	private readonly JointWithSpaceParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public JointWithSpaceParamPresenter(IJointWithSpaceParamUI view, JointWithSpaceParam param, IContextInvoker contextInvoker)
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
			_view.MaxSegments = _param.MaxSegments;
			_view.MinGroupSize = _param.MinGroupSize;
			_view.Threshold = _param.Threshold;
			_view.MinInterval = _param.MinInterval;
			_view.LocationType = _param.LocationType;
			_view.FallbackHeightEnabled = _param.FallbackHeightEnabled;
			_view.NumOfPointsToAverageOut = _param.NumOfPointsToAverageOut;
			_view.LocalizedSearchEnabled = _param.LocalizedSearchEnabled;
			_view.LocalizedSearchRange = _param.LocalizedSearchRange;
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
			_view.MaxSegments = _param.MaxSegments;
			break;
		case 16:
			_view.MinGroupSize = _param.MinGroupSize;
			break;
		case 8:
			_view.Threshold = _param.Threshold;
			break;
		case 32:
			_view.MinInterval = _param.MinInterval;
			break;
		case 64:
			_view.LocationType = _param.LocationType;
			break;
		case 128:
			_view.FallbackHeightEnabled = _param.FallbackHeightEnabled;
			break;
		case 256:
			_view.NumOfPointsToAverageOut = _param.NumOfPointsToAverageOut;
			break;
		case 512:
			_view.LocalizedSearchEnabled = _param.LocalizedSearchEnabled;
			break;
		case 1024:
			_view.LocalizedSearchRange = _param.LocalizedSearchRange;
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
			case "MaxSegments":
				_param.MaxSegments = _view.MaxSegments;
				break;
			case "MinGroupSize":
				_param.MinGroupSize = _view.MinGroupSize;
				break;
			case "Threshold":
				_param.Threshold = _view.Threshold;
				break;
			case "MinInterval":
				_param.MinInterval = _view.MinInterval;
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
			case "LocalizedSearchEnabled":
				_param.LocalizedSearchEnabled = _view.LocalizedSearchEnabled;
				break;
			case "LocalizedSearchRange":
				_param.LocalizedSearchRange = _view.LocalizedSearchRange;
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
