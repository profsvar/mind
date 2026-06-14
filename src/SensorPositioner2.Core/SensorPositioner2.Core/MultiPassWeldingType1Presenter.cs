using System;
using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType1Presenter : IDisposable
{
	private readonly IMultiPassWeldingType1UI _view;

	private readonly MultiPassWeldingType1Param _param;

	private readonly MultiPassWeldingType1State _state;

	private readonly Action<object, KeyableObjectChangedEventArgs> _paramEventHandler;

	private readonly Action<object, KeyableObjectChangedEventArgs> _stateEventHandler;

	private bool _ignoreView;

	private bool _initialized;

	public MultiPassWeldingType1Presenter(IMultiPassWeldingType1UI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_param = Sys.Instance.ParamSource.MultiPassWeldingType1;
		_state = Sys.Instance.ShMem.MultiPassWeldingType1State;
		_paramEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(ParamChanged);
		_stateEventHandler = contextInvoker.EventMethod<KeyableObjectChangedEventArgs>(StateChanged);
		_param.ParamChanged += _paramEventHandler.Invoke;
		_state.KeyableObjectChanged += _stateEventHandler.Invoke;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.Step = _param.Step;
			_view.CurrentManualPosition = _param.RowPosition;
			_view.Mode = _state.Mode;
			UpdateManualRowCount(_param.RowCount);
			UpdateAutoState(_state.AutoState);
			_view.IncAutoRowCountCommand = new SimpleCommand(delegate
			{
				_state.AlterRowCountAutoState(1);
			});
			_view.DecAutoRowCountCommand = new SimpleCommand(delegate
			{
				_state.AlterRowCountAutoState(-1);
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
			UpdateManualRowCount(_param.RowCount);
			break;
		case 4:
			_view.CurrentManualPosition = _param.RowPosition;
			break;
		case 8:
			_view.Step = _param.Step;
			break;
		}
		_ignoreView = ignoreView;
	}

	private void StateChanged(KeyableObjectChangedEventArgs e)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		switch (e.Key)
		{
		case 1:
			_view.Mode = _state.Mode;
			break;
		case 3:
			UpdateAutoState(_state.AutoState);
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
			case "Mode":
				_state.Mode = _view.Mode;
				break;
			case "Step":
				_param.Step = _view.Step;
				break;
			case "ManualRowCount":
				_param.RowCount = _view.ManualRowCount;
				break;
			case "CurrentManualPosition":
				_param.RowPosition = _view.CurrentManualPosition;
				break;
			}
		}
	}

	private void UpdateManualRowCount(int rowCount)
	{
		_view.ManualRowCount = rowCount;
		_view.SetMaxManualPosition(rowCount);
	}

	private void UpdateAutoState(MultiPassWeldingAutoState val)
	{
		_view.SetAutoState(val);
		_view.SetIsRowCountChangable(val?.CanAlterRowCount ?? false);
	}

	public void Dispose()
	{
		_param.ParamChanged -= _paramEventHandler.Invoke;
		_state.KeyableObjectChanged -= _stateEventHandler.Invoke;
		_view.PropertyChanged -= ViewPropertyChanged;
		_view.IncAutoRowCountCommand = null;
		_view.DecAutoRowCountCommand = null;
	}
}
