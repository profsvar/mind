using System;
using System.Collections.Generic;
using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DiscreteOutputsPresenter : IDisposable
{
	private readonly IDiscreteOutputsUI _view;

	private readonly ITargetPosition _targetPosition;

	private readonly IContextInvoker _contextInvoker;

	private readonly Dictionary<int, Action> _shMemActions;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private readonly DiscreteOutputParam _param;

	private bool _ignoreView;

	private bool _initialized;

	public DiscreteOutputsPresenter(IDiscreteOutputsUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_contextInvoker = contextInvoker;
		_targetPosition = view.TargetPosition;
		_shMemActions = new Dictionary<int, Action>
		{
			{ 9, OnShMemCurrentDiscreteOutputs },
			{ 14, OnShMemIsLicensed }
		};
		_param = Sys.Instance.ParamSource.DiscreteOutput;
		_paramEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		_param.ParamChanged += _paramEventHandler.Invoke;
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			ShMem shMem = Sys.Instance.ShMem;
			_view.SetCurrentState(shMem.CurrentDiscreteOutputs);
			_view.SetIsAutoModeEnabled(shMem.IsLicensed.GetValueOrDefault());
			UpdateAutoMode();
			_targetPosition.SetCurrentTargetX(_param.Target.X);
			_targetPosition.SetCurrentTargetY(_param.Target.Y);
			_targetPosition.TargetXByCurrentCommand = new SimpleCommand(OnTargetXByCurrentCommand);
			_targetPosition.TargetYByCurrentCommand = new SimpleCommand(OnTargetYByCurrentCommand);
			_targetPosition.TargetByCurrentCommand = new SimpleCommand(OnTargetByCurrentCommand);
			_targetPosition.ClearTargetCommand = new SimpleCommand(delegate
			{
				_param.Target = Vertex2F.Invalid;
			});
			_targetPosition.ClearTargetXCommand = new SimpleCommand(delegate
			{
				_param.SetTargetX(double.NaN);
			});
			_targetPosition.ClearTargetYCommand = new SimpleCommand(delegate
			{
				_param.SetTargetY(double.NaN);
			});
			_targetPosition.CorrectTargetXCommand = new SimpleCommand(delegate
			{
				_param.SetTargetX(_targetPosition.ManualTargetX);
			});
			_targetPosition.CorrectTargetYCommand = new SimpleCommand(delegate
			{
				_param.SetTargetY(_targetPosition.ManualTargetY);
			});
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
		case 64:
			UpdateAutoMode();
			break;
		case 2:
			_targetPosition.SetCurrentTargetX(_param.Target.X);
			break;
		case 4:
			_targetPosition.SetCurrentTargetY(_param.Target.Y);
			break;
		}
		_ignoreView = ignoreView;
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (_shMemActions.TryGetValue(e.Key, out var value))
		{
			_contextInvoker.RunAction(value);
		}
	}

	private void UpdateAutoMode()
	{
		bool isAutoMode = _param.IsAutoMode;
		_view.AutoMode = isAutoMode;
		_view.SetIsManualMovingEnabled(!isAutoMode);
	}

	private void OnShMemCurrentDiscreteOutputs()
	{
		_view.SetCurrentState(Sys.Instance.ShMem.CurrentDiscreteOutputs);
	}

	private void OnShMemIsLicensed()
	{
		_view.SetIsAutoModeEnabled(Sys.Instance.ShMem.IsLicensed.GetValueOrDefault());
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_ignoreView)
		{
			return;
		}
		string propertyName = e.PropertyName;
		if (!(propertyName == "AutoMode"))
		{
			if (propertyName == "CurrentManualState")
			{
				Sys.Instance.ShMem.ManualDiscreteOutputs = _view.CurrentManualState;
			}
		}
		else
		{
			_param.IsAutoMode = _view.AutoMode;
		}
	}

	private void OnTargetXByCurrentCommand(object val)
	{
		if (GetTargetByCurrent(out var target) && DoubleHelper.IsNumber(target.X))
		{
			_param.SetTargetX(target.X);
		}
	}

	private void OnTargetYByCurrentCommand(object val)
	{
		if (GetTargetByCurrent(out var target) && DoubleHelper.IsNumber(target.Y))
		{
			_param.SetTargetY(target.Y);
		}
	}

	private void OnTargetByCurrentCommand(object val)
	{
		if (GetTargetByCurrent(out var target) && target.IsValid)
		{
			_param.Target = target;
		}
	}

	private static bool GetTargetByCurrent(out Vertex2F target)
	{
		Vertex2F? lastDefaultPoint = Sys.Instance.ShMem.LastDefaultPoint;
		if (!Sys.Instance.ShMem.IsReplayMode && lastDefaultPoint.HasValue)
		{
			target = lastDefaultPoint.Value;
			return true;
		}
		target = Vertex2F.Invalid;
		return false;
	}

	public void Dispose()
	{
		_param.ParamChanged -= _paramEventHandler.Invoke;
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_view.PropertyChanged -= ViewPropertyChanged;
		_targetPosition.TargetXByCurrentCommand = null;
		_targetPosition.TargetYByCurrentCommand = null;
		_targetPosition.TargetByCurrentCommand = null;
		_targetPosition.ClearTargetCommand = null;
		_targetPosition.ClearTargetXCommand = null;
		_targetPosition.ClearTargetYCommand = null;
		_targetPosition.CorrectTargetXCommand = null;
		_targetPosition.CorrectTargetYCommand = null;
	}
}
