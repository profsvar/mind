using System;
using System.Collections.Generic;
using System.Device.Gpio;
using System.Device.Gpio.Drivers;
using System.Threading;

namespace SensorPositioner2.Core;

internal sealed class GpioBoard : IDisposable
{
	private const int DebounceTimerInterval = 5;

	private readonly object _locker = new object();

	private readonly Dictionary<int, GpioController> _controllers;

	private readonly Dictionary<long, GpioPinConfiguration> _enabledPins;

	private readonly Dictionary<GpioPinConfiguration, TimeSpan> _debouncedPins;

	private Timer _debounceTimer;

	private bool _isTimerRunning;

	private bool _isInitialized;

	private bool _isDisposed;

	public List<GpioPinConfiguration> EnabledPins
	{
		get
		{
			lock (_locker)
			{
				return new List<GpioPinConfiguration>(_enabledPins.Values);
			}
		}
	}

	public event GpioPinChangedEventHandler GpioPinChanged;

	public GpioBoard()
	{
		_controllers = new Dictionary<int, GpioController>();
		_enabledPins = new Dictionary<long, GpioPinConfiguration>();
		_debouncedPins = new Dictionary<GpioPinConfiguration, TimeSpan>();
	}

	public void Init(IEnumerable<GpioPinConfiguration> pins)
	{
		lock (_locker)
		{
			if (_isInitialized)
			{
				throw new InvalidOperationException();
			}
			_isInitialized = true;
			HashSet<int> hashSet = new HashSet<int>();
			foreach (GpioPinConfiguration pin in pins)
			{
				if (hashSet.Contains(pin.Chip) || !TryGetGpioController(pin.Chip, out var controller))
				{
					hashSet.Add(pin.Chip);
				}
				else
				{
					if (!TryOpen(pin, controller))
					{
						continue;
					}
					_enabledPins.Add(GetKey(pin), pin);
					if (pin.Mode != 1)
					{
						controller.RegisterCallbackForPinValueChangedEvent(pin.Number, PinEventTypes.Rising | PinEventTypes.Falling, delegate(object s, PinValueChangedEventArgs e)
						{
							PinChanged(pin.Chip, e.PinNumber);
						});
						if (_debounceTimer == null && pin.DebounceDelay > 0)
						{
							_debounceTimer = new Timer(DebounceTimerHandler, null, -1, -1);
						}
					}
				}
			}
		}
	}

	private bool TryGetGpioController(int chip, out GpioController controller)
	{
		if (_controllers.TryGetValue(chip, out controller))
		{
			return true;
		}
		controller = null;
		LibGpiodDriver libGpiodDriver = null;
		try
		{
			libGpiodDriver = new LibGpiodDriver(chip);
			controller = new GpioController(PinNumberingScheme.Logical, libGpiodDriver);
			_controllers[chip] = controller;
			return true;
		}
		catch (Exception ex)
		{
			MessagesSP.Msg.TraceError(300, chip, ex.Message);
			controller?.Dispose();
			libGpiodDriver?.Dispose();
			controller = null;
			return false;
		}
	}

	private bool TryOpen(GpioPinConfiguration pin, GpioController controller)
	{
		try
		{
			controller.OpenPin(pin.Number, ToPinMode(pin.Mode));
			return true;
		}
		catch (Exception ex)
		{
			MessagesSP.Msg.TraceError(301, pin.Chip, pin.Number, ex.Message);
			return false;
		}
	}

	public bool TryReadState(GpioPinConfiguration pin, out bool state)
	{
		lock (_locker)
		{
			state = false;
			if (!CheckIsEnabled(pin))
			{
				return false;
			}
			try
			{
				PinValue pinValue = _controllers[pin.Chip].Read(pin.Number);
				state = pinValue == pin.OnValue;
				return true;
			}
			catch (Exception ex)
			{
				MessagesSP.Msg.TraceError(302, pin.Chip, pin.Number, ex.Message);
				return false;
			}
		}
	}

	public bool TryWriteState(GpioPinConfiguration pin, bool state)
	{
		lock (_locker)
		{
			if (!CheckIsEnabled(pin) || pin.Mode != 1)
			{
				return false;
			}
			try
			{
				PinValue value = ((state == pin.OnValue) ? PinValue.High : PinValue.Low);
				_controllers[pin.Chip].Write(pin.Number, value);
				return true;
			}
			catch (Exception ex)
			{
				MessagesSP.Msg.TraceError(303, pin.Chip, pin.Number, ex.Message);
				return false;
			}
		}
	}

	private bool CheckIsEnabled(GpioPinConfiguration pin)
	{
		if (pin == null)
		{
			return false;
		}
		if (_enabledPins.TryGetValue(GetKey(pin), out var value))
		{
			return value == pin;
		}
		return false;
	}

	private void PinChanged(int chip, int number)
	{
		long key = GetKey(chip, number);
		GpioPinConfiguration value;
		lock (_locker)
		{
			if (!_enabledPins.TryGetValue(key, out value) || _debouncedPins.ContainsKey(value))
			{
				return;
			}
			if (value.DebounceDelay > 0)
			{
				_debouncedPins[value] = Sys.Instance.LocalSystemContext.Timestamp;
				if (!_isTimerRunning)
				{
					_isTimerRunning = true;
					_debounceTimer.Change(5, -1);
				}
				return;
			}
		}
		NotifyPinChanged(value);
	}

	private void DebounceTimerHandler(object state)
	{
		TimeSpan timestamp = Sys.Instance.LocalSystemContext.Timestamp;
		List<GpioPinConfiguration> list = null;
		lock (_locker)
		{
			if (_isDisposed)
			{
				return;
			}
			foreach (KeyValuePair<GpioPinConfiguration, TimeSpan> debouncedPin in _debouncedPins)
			{
				if ((timestamp - debouncedPin.Value).TotalMilliseconds >= (double)debouncedPin.Key.DebounceDelay)
				{
					if (list == null)
					{
						list = new List<GpioPinConfiguration>();
					}
					list.Add(debouncedPin.Key);
				}
			}
			if (list != null)
			{
				foreach (GpioPinConfiguration item in list)
				{
					_debouncedPins.Remove(item);
				}
			}
			if (_debouncedPins.Count == 0)
			{
				_isTimerRunning = false;
			}
			else
			{
				_debounceTimer.Change(5, -1);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (GpioPinConfiguration item2 in list)
		{
			NotifyPinChanged(item2);
		}
	}

	private void NotifyPinChanged(GpioPinConfiguration pin)
	{
		this.GpioPinChanged?.Invoke(this, new GpioPinChangedEventArgs(pin));
	}

	private static long GetKey(GpioPinConfiguration pin)
	{
		return GetKey(pin.Chip, pin.Number);
	}

	private static long GetKey(int chip, int number)
	{
		checked
		{
			return (unchecked((long)chip) << 32) + number;
		}
	}

	private static PinMode ToPinMode(int val)
	{
		return val switch
		{
			0 => PinMode.Input, 
			1 => PinMode.Output, 
			2 => PinMode.InputPullDown, 
			3 => PinMode.InputPullUp, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (_isDisposed)
			{
				return;
			}
			_isDisposed = true;
			_enabledPins.Clear();
			_debouncedPins.Clear();
			foreach (GpioController value in _controllers.Values)
			{
				value.Dispose();
			}
			_controllers.Clear();
			_debounceTimer?.Change(-1, -1);
			_debounceTimer?.Dispose();
		}
	}
}
