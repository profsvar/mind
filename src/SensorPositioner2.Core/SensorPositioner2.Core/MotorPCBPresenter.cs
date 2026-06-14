using System;
using System.Collections.Generic;
using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MotorPCBPresenter : IDisposable
{
	private readonly IMotorPCBUI _view;

	private readonly ITargetPosition _targetPosition;

	private readonly IContextInvoker _contextInvoker;

	private readonly Dictionary<int, Action> _shMemActions;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private readonly MotorPCBParam _param;

	private bool _ignoreView;

	private bool _initialized;

	public MotorPCBPresenter(IMotorPCBUI view, IContextInvoker contextInvoker)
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
			{ 17, OnShMemMotorPCBState },
			{ 13, OnShMemMotorPCBDriveState },
			{ 14, OnShMemIsLicensed }
		};
		_param = Sys.Instance.ParamSource.MotorPCB;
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
			_view.SetStatus(shMem.MotorPCBState);
			_view.SetDriveStatus(shMem.MotorPCBDriveState);
			_view.SetIsAutoModeEnabled(shMem.IsLicensed.GetValueOrDefault());
			UpdateAutoMode();
			UpdateViewTargetX();
			UpdateViewTargetY();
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
		case 2:
			UpdateAutoMode();
			break;
		case 128:
			UpdateViewTargetX();
			break;
		case 256:
			UpdateViewTargetY();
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

	private void OnShMemMotorPCBState()
	{
		_view.SetStatus(Sys.Instance.ShMem.MotorPCBState);
	}

	private void OnShMemMotorPCBDriveState()
	{
		_view.SetDriveStatus(Sys.Instance.ShMem.MotorPCBDriveState);
	}

	private void OnShMemIsLicensed()
	{
		_view.SetIsAutoModeEnabled(Sys.Instance.ShMem.IsLicensed.GetValueOrDefault());
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView)
		{
			switch (e.PropertyName)
			{
			case "AutoMode":
				_param.IsAutoMode = _view.AutoMode;
				break;
			case "ManualHDrive":
				Sys.Instance.ShMem.MotorPCBManualHDrive = _view.ManualHDrive;
				break;
			case "ManualVDrive":
				Sys.Instance.ShMem.MotorPCBManualVDrive = _view.ManualVDrive;
				break;
			}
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
		Result currentResult_Shared = Sys.Instance.ShMem.GetCurrentResult_Shared();
		if (currentResult_Shared == null)
		{
			target = Vertex2F.Invalid;
			return false;
		}
		target = currentResult_Shared.DefaultPoint;
		currentResult_Shared.SharedDispose();
		return true;
	}

	private void UpdateAutoMode()
	{
		bool isAutoMode = _param.IsAutoMode;
		_view.AutoMode = isAutoMode;
		_view.SetIsManualMoveControlsEnabled(!isAutoMode);
	}

	private void UpdateViewTargetX()
	{
		_targetPosition.SetCurrentTargetX(_param.Target.X);
	}

	private void UpdateViewTargetY()
	{
		_targetPosition.SetCurrentTargetY(_param.Target.Y);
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
