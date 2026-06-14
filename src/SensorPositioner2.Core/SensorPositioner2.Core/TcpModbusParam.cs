using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class TcpModbusParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int CoordinateSystemKey = 2;

	public const int TargetXKey = 4;

	public const int TargetYKey = 8;

	private bool _isEnabled;

	private ModbusCoordinateSystem _coordinateSystem;

	private Vertex2F _target;

	public override ParamType Type => ParamType.TcpModbus;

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

	public ModbusCoordinateSystem CoordinateSystem
	{
		get
		{
			lock (_locker)
			{
				return _coordinateSystem;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetCoordinateSystem(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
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
				NotifyParamChanged(4);
			}
			if (targetYChanged)
			{
				NotifyParamChanged(8);
			}
		}
	}

	public TcpModbusParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, ModbusCoordinateSystem.Sensor, Vertex2F.Invalid, locker, notifyInvoker)
	{
	}

	public TcpModbusParam(bool isEnabled, ModbusCoordinateSystem coordinateSystem, Vertex2F target, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateTarget(target.X) || !ValidateTarget(target.Y) || !ValidateCoordinateSystem(coordinateSystem))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_coordinateSystem = coordinateSystem;
		_target = target;
	}

	private TcpModbusParam(object locker)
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

	private bool SetCoordinateSystem(ModbusCoordinateSystem val)
	{
		if (!ValidateCoordinateSystem(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_coordinateSystem == val)
		{
			return false;
		}
		_coordinateSystem = val;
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
		NotifyParamChanged(4);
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
		NotifyParamChanged(8);
	}

	private static bool ValidateCoordinateSystem(ModbusCoordinateSystem val)
	{
		if (val >= ModbusCoordinateSystem.Sensor)
		{
			return val <= ModbusCoordinateSystem.ExternalDelta;
		}
		return false;
	}

	private static bool ValidateTarget(double val)
	{
		if (!(val >= -10000.0) || !(val <= 10000.0))
		{
			return double.IsNaN(val);
		}
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new TcpModbusParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is TcpModbusParam tcpModbusParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = tcpModbusParam._isEnabled;
		_coordinateSystem = tcpModbusParam._coordinateSystem;
		_target = tcpModbusParam._target;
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
		recordWriter.EndianConverter.Convert((int)_coordinateSystem, array, 0);
		recordWriter.Write(3, array, 4);
		recordWriter.EndianConverter.Convert(_target, array, 0);
		recordWriter.Write(6, array, 16);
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
			else if (record.Index == 3 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				ModbusCoordinateSystem @int = (ModbusCoordinateSystem)recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateCoordinateSystem(@int))
				{
					_coordinateSystem = @int;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 6 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				if (ValidateTarget(vertex2F.X) && ValidateTarget(vertex2F.Y))
				{
					_target = vertex2F;
					key |= 4;
					key |= 8;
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
		if (!(otherInstance is TcpModbusParam tcpModbusParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(tcpModbusParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetCoordinateSystem(tcpModbusParam._coordinateSystem))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && ISetTargetX(tcpModbusParam._target.X, ref _target))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && ISetTargetY(tcpModbusParam._target.Y, ref _target))
		{
			num |= 8;
		}
		return num;
	}
}
