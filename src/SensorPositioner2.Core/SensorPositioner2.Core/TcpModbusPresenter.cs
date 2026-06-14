using System;
using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class TcpModbusPresenter : IDisposable
{
	private readonly ITcpModbusUI _view;

	private readonly IContextInvoker _contextInvoker;

	private readonly ITargetPosition _targetPosition;

	private readonly Dictionary<int, Action> _shMemActions;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private readonly TcpModbusParam _param;

	private bool _initialized;

	public bool SeparateModbusCoordinateLinking
	{
		set
		{
			_targetPosition.SetSeparateCoordinateLinking(value);
		}
	}

	public TcpModbusPresenter(ITcpModbusUI view, IContextInvoker contextInvoker)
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
			{ 6, OnShMemWeldingTorchX },
			{ 7, OnShMemWeldingTorchY },
			{ 8, OnShMemPositionAlongTheWeld },
			{ 15, OnShMemTcpModbusServerState }
		};
		_param = Sys.Instance.ParamSource.TcpModbus;
		_paramEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		_param.ParamChanged += _paramEventHandler.Invoke;
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			ShMem shMem = Sys.Instance.ShMem;
			Vertex2F3 externalCoordinate = shMem.ExternalCoordinate;
			_view.SetServerState(shMem.TcpModbusServerState);
			_view.SetExternalHeight(externalCoordinate.X);
			_view.SetExternalWidth(externalCoordinate.Y);
			_view.SetExternalPosition(externalCoordinate.Z);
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
		}
	}

	private void ParamChanged(KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 4:
			UpdateViewTargetX();
			break;
		case 8:
			UpdateViewTargetY();
			break;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (_shMemActions.TryGetValue(e.Key, out var value))
		{
			_contextInvoker.RunAction(value);
		}
	}

	private void OnShMemWeldingTorchX()
	{
		_view.SetExternalHeight(Sys.Instance.ShMem.WeldingTorchX);
	}

	private void OnShMemWeldingTorchY()
	{
		_view.SetExternalWidth(Sys.Instance.ShMem.WeldingTorchY);
	}

	private void OnShMemPositionAlongTheWeld()
	{
		_view.SetExternalPosition(Sys.Instance.ShMem.PositionAlongTheWeld);
	}

	private void OnShMemTcpModbusServerState()
	{
		_view.SetServerState(Sys.Instance.ShMem.TcpModbusServerState);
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
