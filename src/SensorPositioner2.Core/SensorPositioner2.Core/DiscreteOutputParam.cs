using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class DiscreteOutputParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int TargetXKey = 2;

	public const int TargetYKey = 4;

	public const int WindowXKey = 8;

	public const int WindowYKey = 16;

	public const int AntiHysteresisKey = 32;

	public const int IsAutoModeKey = 64;

	private bool _isEnabled;

	private Vertex2F _target;

	private double _windowX;

	private double _windowY;

	private double _antiHysteresis;

	private bool _isAutoMode;

	public override ParamType Type => ParamType.DiscreteOutput;

	public bool IsEnabled
	{
		get
		{
			lock (_locker)
			{
				return _isEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public bool IsAutoMode
	{
		get
		{
			lock (_locker)
			{
				return _isAutoMode;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsAutoMode(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
		}
	}

	public Vertex2F Target
	{
		get
		{
			lock (_locker)
			{
				return _target;
			}
		}
		set
		{
			DeniedModificationCheck();
			bool targetXChanged;
			bool targetYChanged;
			lock (_locker)
			{
				SetTarget(value, out targetXChanged, out targetYChanged);
			}
			if (targetXChanged)
			{
				NotifyParamChanged(2);
			}
			if (targetYChanged)
			{
				NotifyParamChanged(4);
			}
		}
	}

	public double WindowX
	{
		get
		{
			lock (_locker)
			{
				return _windowX;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWindowX(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public double WindowY
	{
		get
		{
			lock (_locker)
			{
				return _windowY;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWindowY(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double AntiHysteresis
	{
		get
		{
			lock (_locker)
			{
				return _antiHysteresis;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetAntiHysteresis(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public DiscreteOutputParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, isAutoMode: false, Vertex2F.Invalid, 1.0, 1.0, 0.16, locker, notifyInvoker)
	{
	}

	public DiscreteOutputParam(bool isEnabled, bool isAutoMode, Vertex2F target, double windowX, double windowY, double antiHysteresis, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateTarget(target.X) || !ValidateTarget(target.Y) || !ValidateWindow(windowX) || !ValidateWindow(windowY) || !ValidateAntiHysteresis(antiHysteresis))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_isAutoMode = isAutoMode;
		_target = target;
		_windowX = windowX;
		_windowY = windowY;
		_antiHysteresis = antiHysteresis;
	}

	private DiscreteOutputParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private bool SetIsEnabled(bool val)
	{
		if (_isEnabled == val)
		{
			return false;
		}
		_isEnabled = val;
		return true;
	}

	private bool SetIsAutoMode(bool val)
	{
		if (_isAutoMode == val)
		{
			return false;
		}
		_isAutoMode = val;
		return true;
	}

	private static bool ISetTargetX(double val, ref Vertex2F target)
	{
		if (!ValidateTarget(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (target.X.Equals(val))
		{
			return false;
		}
		target = new Vertex2F(val, target.Y);
		return true;
	}

	private static bool ISetTargetY(double val, ref Vertex2F target)
	{
		if (!ValidateTarget(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (target.Y.Equals(val))
		{
			return false;
		}
		target = new Vertex2F(target.X, val);
		return true;
	}

	private void SetTarget(Vertex2F val, out bool targetXChanged, out bool targetYChanged)
	{
		Vertex2F target = _target;
		targetXChanged = ISetTargetX(val.X, ref target);
		targetYChanged = ISetTargetY(val.Y, ref target);
		_target = target;
	}

	private bool SetWindowX(double val)
	{
		if (!ValidateWindow(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_windowX == val)
		{
			return false;
		}
		_windowX = val;
		return true;
	}

	private bool SetWindowY(double val)
	{
		if (!ValidateWindow(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_windowY == val)
		{
			return false;
		}
		_windowY = val;
		return true;
	}

	private bool SetAntiHysteresis(double val)
	{
		if (!ValidateAntiHysteresis(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_antiHysteresis == val)
		{
			return false;
		}
		_antiHysteresis = val;
		return true;
	}

	public void SetTargetX(double val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			if (!ISetTargetX(val, ref _target))
			{
				return;
			}
		}
		NotifyParamChanged(2);
	}

	public void SetTargetY(double val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			if (!ISetTargetY(val, ref _target))
			{
				return;
			}
		}
		NotifyParamChanged(4);
	}

	public void ChangeState(bool isEnabled, bool isAutoMode)
	{
		DeniedModificationCheck();
		bool flag;
		bool flag2;
		lock (_locker)
		{
			flag = SetIsEnabled(isEnabled);
			flag2 = flag && SetIsAutoMode(isAutoMode);
		}
		if (flag)
		{
			NotifyParamChanged(1);
		}
		if (flag2)
		{
			NotifyParamChanged(64);
		}
	}

	private static bool ValidateTarget(double val)
	{
		if (!(val >= -10000.0) || !(val <= 10000.0))
		{
			return double.IsNaN(val);
		}
		return true;
	}

	private static bool ValidateWindow(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	private static bool ValidateAntiHysteresis(double val)
	{
		if (val >= 0.0)
		{
			return val <= 0.99;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new DiscreteOutputParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is DiscreteOutputParam discreteOutputParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = discreteOutputParam._isEnabled;
		_target = discreteOutputParam._target;
		_windowX = discreteOutputParam._windowX;
		_windowY = discreteOutputParam._windowY;
		_antiHysteresis = discreteOutputParam._antiHysteresis;
		_isAutoMode = discreteOutputParam._isAutoMode;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
	}

	public override void ChangeRefCounter(int val)
	{
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		byte data = checked((byte)(_isEnabled ? 1 : 0));
		recordWriter.Write(1, data);
		recordWriter.EndianConverter.Convert(_target, array, 0);
		recordWriter.Write(2, array, 16);
		recordWriter.EndianConverter.Convert(_windowX, array, 0);
		recordWriter.Write(3, array, 8);
		recordWriter.EndianConverter.Convert(_windowY, array, 0);
		recordWriter.Write(4, array, 8);
		recordWriter.EndianConverter.Convert(_antiHysteresis, array, 0);
		recordWriter.Write(5, array, 8);
		SimpleBufferPool.Instance16.Free(array);
	}

	public override bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		DeniedModificationCheck();
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 1)
			{
				byte b = recordReader.Read();
				if (b <= 1)
				{
					_isEnabled = b == 1;
					key |= 1;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 2 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				if (ValidateTarget(vertex2F.X) && ValidateTarget(vertex2F.Y))
				{
					_target = vertex2F;
					key |= 2;
					key |= 4;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateWindow(@double))
				{
					_windowX = @double;
					key |= 8;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 4 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double2 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateWindow(double2))
				{
					_windowY = double2;
					key |= 16;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 5 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double3 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateAntiHysteresis(double3))
				{
					_antiHysteresis = double3;
					key |= 32;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		SimpleBufferPool.Instance16.Free(buffer);
		return result;
	}

	public override int SetParam(BaseParam otherInstance, int key)
	{
		if (!(otherInstance is DiscreteOutputParam discreteOutputParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(discreteOutputParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 0x40u) != 0 && SetIsAutoMode(discreteOutputParam._isAutoMode))
		{
			num |= 0x40;
		}
		if (((uint)key & 2u) != 0 && ISetTargetX(discreteOutputParam._target.X, ref _target))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && ISetTargetY(discreteOutputParam._target.Y, ref _target))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetWindowX(discreteOutputParam._windowX))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetWindowY(discreteOutputParam._windowY))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetAntiHysteresis(discreteOutputParam._antiHysteresis))
		{
			num |= 0x20;
		}
		return num;
	}
}
