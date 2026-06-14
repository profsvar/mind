using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DepthAnalyzerPresenter : IDisposable
{
	private readonly IDepthAnalyzerUI _view;

	private readonly DepthAnalyzerParam _param;

	private readonly GeneralParam _generalParam;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private readonly Action<object, KeyableObjectChangedEventArgs> _generalParamEventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public Result Result
	{
		set
		{
			if (value.AlgoIOs[value.MainAlgoIndex] is AlgoType2IO algoType2IO)
			{
				_view.SetAvgBaseLineAngle(algoType2IO.AvgBaseLineAngle);
				_view.SetCurrentDepth(algoType2IO.Depth);
				_view.SetAtCenterStatus(algoType2IO.IsAtCenter.GetValueOrDefault());
				_view.SetEffectiveLeftSidewallAngle(algoType2IO.EffectiveLeftSidewallAngle);
				_view.SetEffectiveRightSidewallAngle(algoType2IO.EffectiveRightSidewallAngle);
			}
		}
	}

	public DepthAnalyzerPresenter(IDepthAnalyzerUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_param = Sys.Instance.ParamSource.DepthAnalyzer;
		_generalParam = Sys.Instance.ParamSource.General;
		_paramEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		_generalParamEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(GeneralParamChanged);
		_param.ParamChanged += _paramEventHandler.Invoke;
		_generalParam.ParamChanged += _generalParamEventHandler.Invoke;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.LeftSidewallAngle = _param.LeftSidewallAngle;
			_view.RightSidewallAngle = _param.RightSidewallAngle;
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			_view.LeftEdgeGap = _param.LeftEdgeGap;
			_view.RightEdgeGap = _param.RightEdgeGap;
			_view.LocationType = _param.LocationType;
			_view.WeldingWireDiameter = _generalParam.WeldingWireDiameter;
			_view.SetAvgBaseLineAngle(double.NaN);
			_view.SetCurrentDepth(double.NaN);
			_view.SetAtCenterStatus(val: false);
			_view.SetEffectiveLeftSidewallAngle(double.NaN);
			_view.SetEffectiveRightSidewallAngle(double.NaN);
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
		case 16:
			_view.LeftSidewallAngle = _param.LeftSidewallAngle;
			break;
		case 32:
			_view.RightSidewallAngle = _param.RightSidewallAngle;
			break;
		case 1024:
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			break;
		case 8192:
			_view.LeftEdgeGap = _param.LeftEdgeGap;
			break;
		case 16384:
			_view.RightEdgeGap = _param.RightEdgeGap;
			break;
		case 2048:
			_view.LocationType = _param.LocationType;
			break;
		}
		_ignoreView = ignoreView;
	}

	private void GeneralParamChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		if (e.Key == 128)
		{
			_view.WeldingWireDiameter = _generalParam.WeldingWireDiameter;
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView)
		{
			switch (e.PropertyName)
			{
			case "LeftSidewallAngle":
				_param.LeftSidewallAngle = _view.LeftSidewallAngle;
				break;
			case "RightSidewallAngle":
				_param.RightSidewallAngle = _view.RightSidewallAngle;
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
			case "WeldingWireDiameter":
				_generalParam.WeldingWireDiameter = _view.WeldingWireDiameter;
				break;
			case "LocationType":
				_param.LocationType = _view.LocationType;
				break;
			}
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _paramEventHandler.Invoke;
		_generalParam.ParamChanged -= _generalParamEventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
