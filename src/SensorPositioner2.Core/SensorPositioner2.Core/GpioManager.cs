using System;
using System.Collections.Generic;
using System.Linq;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class GpioManager : IDisposable
{
	private readonly GpioBoard _board;

	private readonly Dictionary<int, GpioPinConfiguration> _configuration;

	private readonly Dictionary<GpioPinConfiguration, int> _configurationInv;

	private readonly ParamSource _params;

	public GpioManager(Dictionary<int, GpioPinConfiguration> configuration)
	{
		_configuration = configuration ?? throw new ArgumentNullException();
		_configurationInv = new Dictionary<GpioPinConfiguration, int>(configuration.Count);
		_params = Sys.Instance.ParamSource;
		_board = new GpioBoard();
		_board.GpioPinChanged += BoardGpioPinChanged;
		foreach (KeyValuePair<int, GpioPinConfiguration> item in configuration)
		{
			_configurationInv.Add(item.Value, item.Key);
		}
	}

	public void Init()
	{
		_board.Init(_configuration.Values);
		List<GpioPinConfiguration> enabledPins = _board.EnabledPins;
		List<int> list = new List<int>(enabledPins.Count);
		foreach (GpioPinConfiguration item in enabledPins)
		{
			int num = _configurationInv[item];
			list.Add(num);
			if (num == 21)
			{
				SetTestInput(item);
			}
		}
		list.Sort();
		MessagesSP.Msg.TraceInformation(320, string.Join(", ", list.Select((int n) => n.ToString())));
	}

	private void BoardGpioPinChanged(object sender, GpioPinChangedEventArgs e)
	{
		switch (_configurationInv[e.Pin])
		{
		case 1:
			SetNextProfileType(e.Pin);
			break;
		case 11:
			SetDiscreteOutputsAutoMode(e.Pin);
			break;
		case 12:
			SetDiscreteOutputs(e.Pin, DiscreteOutputs.Up);
			break;
		case 13:
			SetDiscreteOutputs(e.Pin, DiscreteOutputs.Down);
			break;
		case 14:
			SetDiscreteOutputs(e.Pin, DiscreteOutputs.Left);
			break;
		case 15:
			SetDiscreteOutputs(e.Pin, DiscreteOutputs.Right);
			break;
		case 21:
			SetTestInput(e.Pin);
			break;
		}
	}

	private void SetNextProfileType(GpioPinConfiguration pin)
	{
		if (_board.TryReadState(pin, out var state) && state)
		{
			Sys.Instance.ShMem.ShiftCurrentType();
		}
	}

	private void SetDiscreteOutputs(GpioPinConfiguration pin, DiscreteOutputs target)
	{
		bool state;
		DiscreteOutputs manualDiscreteOutputs = ((_board.TryReadState(pin, out state) && state) ? target : DiscreteOutputs.None);
		Sys.Instance.ShMem.ManualDiscreteOutputs = manualDiscreteOutputs;
	}

	private void SetDiscreteOutputsAutoMode(GpioPinConfiguration pin)
	{
		if (_board.TryReadState(pin, out var state))
		{
			_params.DiscreteOutput.IsAutoMode = state;
		}
	}

	private void SetTestInput(GpioPinConfiguration pin)
	{
		if (_board.TryReadState(pin, out var state) && _configuration.TryGetValue(22, out var value))
		{
			_board.TryWriteState(value, state);
		}
	}

	public void Dispose()
	{
		_board.GpioPinChanged -= BoardGpioPinChanged;
		_board.Dispose();
	}
}
