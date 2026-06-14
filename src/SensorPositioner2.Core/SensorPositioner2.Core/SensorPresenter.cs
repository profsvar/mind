using System;
using System.Collections.Generic;
using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class SensorPresenter : IDisposable
{
	private readonly ISensorUI _view;

	private readonly IContextInvoker _contextInvoker;

	private readonly Dictionary<int, Action> _shMemActions;

	private bool _ignoreView;

	private bool _initialized;

	private double _tempLimit;

	private double _lastTemp;

	public bool ShowTemp
	{
		set
		{
			_view.SetShowTemp(value);
		}
	}

	public double TempLimit
	{
		set
		{
			_tempLimit = value;
			_view.SetIsHighTemp(IsHighTemp);
		}
	}

	private bool IsHighTemp => _lastTemp >= _tempLimit;

	public SensorPresenter(ISensorUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_contextInvoker = contextInvoker;
		_shMemActions = new Dictionary<int, Action>
		{
			{
				4,
				delegate
				{
					RunWithIgnoredView(OnShMemIsReading);
				}
			},
			{
				2,
				delegate
				{
					RunWithIgnoredView(OnShMemSensorLaserState);
				}
			},
			{ 16, OnShMemSensorState },
			{ 3, OnShMemSensorTemp }
		};
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		_tempLimit = double.NaN;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			ShMem shMem = Sys.Instance.ShMem;
			_view.IsReading = shMem.IsReading;
			_view.LaserState = shMem.SensorLaserState;
			_view.SetState(shMem.SensorState);
			_view.SetShowTemp(val: false);
			SetTemp(shMem.SensorTemp);
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (_shMemActions.TryGetValue(e.Key, out var value))
		{
			_contextInvoker.RunAction(value);
		}
	}

	private void RunWithIgnoredView(Action action)
	{
		bool ignoreView = _ignoreView;
		_ignoreView = true;
		action();
		_ignoreView = ignoreView;
	}

	private void OnShMemSensorTemp()
	{
		SetTemp(Sys.Instance.ShMem.SensorTemp);
	}

	private void OnShMemIsReading()
	{
		_view.IsReading = Sys.Instance.ShMem.IsReading;
	}

	private void OnShMemSensorLaserState()
	{
		_view.LaserState = Sys.Instance.ShMem.SensorLaserState;
	}

	private void OnShMemSensorState()
	{
		_view.SetState(Sys.Instance.ShMem.SensorState);
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_ignoreView)
		{
			return;
		}
		string propertyName = e.PropertyName;
		if (!(propertyName == "IsReading"))
		{
			if (propertyName == "LaserState")
			{
				Sys.Instance.ShMem.SensorLaserState = _view.LaserState;
			}
		}
		else
		{
			Sys.Instance.ShMem.IsReading = _view.IsReading;
		}
	}

	private void SetTemp(double val)
	{
		_lastTemp = val;
		_view.SetTemp(FormatTemp(val));
		_view.SetIsHighTemp(IsHighTemp);
	}

	private static string FormatTemp(double t)
	{
		if (!DoubleHelper.IsNumber(t))
		{
			return MessagesSP.Msg.Get(103);
		}
		return $"{t:F1} °C";
	}

	public void Dispose()
	{
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_view.PropertyChanged -= ViewPropertyChanged;
	}
}
