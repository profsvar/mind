using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DepthAnalyzerParamPresenter : IDisposable
{
	private readonly IDepthAnalyzerParamUI _view;

	private readonly DepthAnalyzerParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _eventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public DepthAnalyzerParamPresenter(IDepthAnalyzerParamUI view, DepthAnalyzerParam param, IContextInvoker contextInvoker)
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
			_view.LeftSidewallAngle = _param.LeftSidewallAngle;
			_view.RightSidewallAngle = _param.RightSidewallAngle;
			_view.SidewallThreshold = _param.SidewallThreshold;
			_view.SidewallAngleTolerance = _param.SidewallAngleTolerance;
			_view.BottomSearchRadius = _param.BottomSearchRadius;
			_view.SidewallDisregardZone = _param.SidewallDisregardZone;
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			_view.LocationType = _param.LocationType;
			_view.CentralZoneTolerance = _param.CentralZoneTolerance;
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
		case 8:
			_view.MinGroupSize = _param.MinGroupSize;
			break;
		case 4:
			_view.Threshold = _param.Threshold;
			break;
		case 16:
			_view.LeftSidewallAngle = _param.LeftSidewallAngle;
			break;
		case 32:
			_view.RightSidewallAngle = _param.RightSidewallAngle;
			break;
		case 64:
			_view.SidewallThreshold = _param.SidewallThreshold;
			break;
		case 128:
			_view.SidewallAngleTolerance = _param.SidewallAngleTolerance;
			break;
		case 256:
			_view.BottomSearchRadius = _param.BottomSearchRadius;
			break;
		case 512:
			_view.SidewallDisregardZone = _param.SidewallDisregardZone;
			break;
		case 1024:
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			break;
		case 2048:
			_view.LocationType = _param.LocationType;
			break;
		case 4096:
			_view.CentralZoneTolerance = _param.CentralZoneTolerance;
			break;
		case 8192:
			_view.LeftEdgeGap = _param.LeftEdgeGap;
			break;
		case 16384:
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
			case "LeftSidewallAngle":
				_param.LeftSidewallAngle = _view.LeftSidewallAngle;
				break;
			case "RightSidewallAngle":
				_param.RightSidewallAngle = _view.RightSidewallAngle;
				break;
			case "SidewallThreshold":
				_param.SidewallThreshold = _view.SidewallThreshold;
				break;
			case "SidewallAngleTolerance":
				_param.SidewallAngleTolerance = _view.SidewallAngleTolerance;
				break;
			case "BottomSearchRadius":
				_param.BottomSearchRadius = _view.BottomSearchRadius;
				break;
			case "SidewallDisregardZone":
				_param.SidewallDisregardZone = _view.SidewallDisregardZone;
				break;
			case "WeldingTorchGap":
				_param.WeldingTorchGap = _view.WeldingTorchGap;
				break;
			case "LocationType":
				_param.LocationType = _view.LocationType;
				break;
			case "CentralZoneTolerance":
				_param.CentralZoneTolerance = _view.CentralZoneTolerance;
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
