using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class MotorPCBParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int IsAutoModeKey = 2;

	public const int DriveVerticallyKey = 4;

	public const int DriveHorizontallyKey = 8;

	public const int XDriveThresholdKey = 16;

	public const int YDriveThresholdKey = 32;

	public const int DelayGapKey = 64;

	public const int TargetXKey = 128;

	public const int TargetYKey = 256;

	private bool _isEnabled;

	private bool _driveVertically;

	private bool _driveHorizontally;

	private double _xDriveThreshold;

	private double _yDriveThreshold;

	private double _delayGap;

	private Vertex2F _target;

	private bool _isAutoMode;

	public override ParamType Type => ParamType.MotorPCB;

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
			NotifyParamChanged(2);
		}
	}

	public bool DriveVertically
	{
		get
		{
			lock (_locker)
			{
				return _driveVertically;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetDriveVertically(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public bool DriveHorizontally
	{
		get
		{
			lock (_locker)
			{
				return _driveHorizontally;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetDriveHorizontally(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public double XDriveThreshold
	{
		get
		{
			lock (_locker)
			{
				return _xDriveThreshold;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetXDriveThreshold(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double YDriveThreshold
	{
		get
		{
			lock (_locker)
			{
				return _yDriveThreshold;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetYDriveThreshold(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public double DelayGap
	{
		get
		{
			lock (_locker)
			{
				return _delayGap;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetDelayGap(value))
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
				NotifyParamChanged(128);
			}
			if (targetYChanged)
			{
				NotifyParamChanged(256);
			}
		}
	}

	public MotorPCBParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, isAutoMode: false, driveVertically: true, driveHorizontally: true, 1.0, 1.0, 0.0, Vertex2F.Invalid, locker, notifyInvoker)
	{
	}

	public MotorPCBParam(bool isEnabled, bool isAutoMode, bool driveVertically, bool driveHorizontally, double xDriveThreshold, double yDriveThreshold, double delayGap, Vertex2F target, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateTarget(target.X) || !ValidateTarget(target.Y) || !ValidateDriveThreshold(xDriveThreshold) || !ValidateDriveThreshold(yDriveThreshold) || !ValidateDelayGap(delayGap))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_isAutoMode = isAutoMode;
		_driveVertically = driveVertically;
		_driveHorizontally = driveHorizontally;
		_xDriveThreshold = xDriveThreshold;
		_yDriveThreshold = yDriveThreshold;
		_delayGap = delayGap;
		_target = target;
	}

	private MotorPCBParam(object locker)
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

	private bool SetDriveVertically(bool val)
	{
		if (_driveVertically == val)
		{
			return false;
		}
		_driveVertically = val;
		return true;
	}

	private bool SetDriveHorizontally(bool val)
	{
		if (_driveHorizontally == val)
		{
			return false;
		}
		_driveHorizontally = val;
		return true;
	}

	private bool SetXDriveThreshold(double val)
	{
		if (!ValidateDriveThreshold(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_xDriveThreshold == val)
		{
			return false;
		}
		_xDriveThreshold = val;
		return true;
	}

	private bool SetYDriveThreshold(double val)
	{
		if (!ValidateDriveThreshold(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_yDriveThreshold == val)
		{
			return false;
		}
		_yDriveThreshold = val;
		return true;
	}

	private bool SetDelayGap(double val)
	{
		if (!ValidateDelayGap(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_delayGap == val)
		{
			return false;
		}
		_delayGap = val;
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
		NotifyParamChanged(128);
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
		NotifyParamChanged(256);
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
			NotifyParamChanged(2);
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

	private static bool ValidateDriveThreshold(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	private static bool ValidateDelayGap(double val)
	{
		if (val >= 0.0)
		{
			return val <= 10000.0;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new MotorPCBParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is MotorPCBParam motorPCBParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = motorPCBParam._isEnabled;
		_driveVertically = motorPCBParam._driveVertically;
		_driveHorizontally = motorPCBParam._driveHorizontally;
		_xDriveThreshold = motorPCBParam._xDriveThreshold;
		_yDriveThreshold = motorPCBParam._yDriveThreshold;
		_delayGap = motorPCBParam._delayGap;
		_target = motorPCBParam._target;
		_isAutoMode = motorPCBParam._isAutoMode;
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
		checked
		{
			byte data = (byte)(_isEnabled ? 1 : 0);
			recordWriter.Write(1, data);
			data = (byte)(_driveVertically ? 1 : 0);
			recordWriter.Write(3, data);
			data = (byte)(_driveHorizontally ? 1 : 0);
			recordWriter.Write(4, data);
			recordWriter.EndianConverter.Convert(_xDriveThreshold, array, 0);
			recordWriter.Write(5, array, 8);
			recordWriter.EndianConverter.Convert(_yDriveThreshold, array, 0);
			recordWriter.Write(6, array, 8);
			recordWriter.EndianConverter.Convert(_delayGap, array, 0);
			recordWriter.Write(9, array, 8);
			recordWriter.EndianConverter.Convert(_target, array, 0);
			recordWriter.Write(10, array, 16);
			SimpleBufferPool.Instance16.Free(array);
		}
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
			else if (record.Index == 3 && record.Length == 1)
			{
				byte b2 = recordReader.Read();
				if (b2 <= 1)
				{
					_driveVertically = b2 == 1;
					key |= 4;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 4 && record.Length == 1)
			{
				byte b3 = recordReader.Read();
				if (b3 <= 1)
				{
					_driveHorizontally = b3 == 1;
					key |= 8;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 5 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateDriveThreshold(@double))
				{
					_xDriveThreshold = @double;
					key |= 16;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 6 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double2 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateDriveThreshold(double2))
				{
					_yDriveThreshold = double2;
					key |= 32;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 9 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double3 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateDelayGap(double3))
				{
					_delayGap = double3;
					key |= 64;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 10 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				if (ValidateTarget(vertex2F.X) && ValidateTarget(vertex2F.Y))
				{
					_target = vertex2F;
					key |= 128;
					key |= 256;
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
		if (!(otherInstance is MotorPCBParam motorPCBParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(motorPCBParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetIsAutoMode(motorPCBParam._isAutoMode))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetDriveVertically(motorPCBParam._driveVertically))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetDriveHorizontally(motorPCBParam._driveHorizontally))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetXDriveThreshold(motorPCBParam._xDriveThreshold))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetYDriveThreshold(motorPCBParam._yDriveThreshold))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetDelayGap(motorPCBParam._delayGap))
		{
			num |= 0x40;
		}
		if (((uint)key & 0x80u) != 0 && ISetTargetX(motorPCBParam._target.X, ref _target))
		{
			num |= 0x80;
		}
		if (((uint)key & 0x100u) != 0 && ISetTargetY(motorPCBParam._target.Y, ref _target))
		{
			num |= 0x100;
		}
		return num;
	}
}
