using System;
using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointTypeVPresenter : IDisposable
{
	private readonly IJointTypeVUI _view;

	private readonly JointTypeVParam _param;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public Result Result
	{
		set
		{
			if (value.AlgoIOs[value.MainAlgoIndex] is AlgoType7IO algoType7IO)
			{
				_view.SetWeldableWidth(algoType7IO.WeldableWidth);
			}
		}
	}

	public JointTypeVPresenter(IJointTypeVUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_param = Sys.Instance.ParamSource.JointTypeV;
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
			_view.WeldingTorchGap = _param.WeldingTorchGap;
			_view.SetWeldableWidth(double.NaN);
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void ParamChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		if (e.Key == 16)
		{
			_view.WeldingTorchGap = _param.WeldingTorchGap;
		}
		_ignoreView = ignoreView;
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView && e.PropertyName == "WeldingTorchGap")
		{
			_param.WeldingTorchGap = _view.WeldingTorchGap;
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= _paramEventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
