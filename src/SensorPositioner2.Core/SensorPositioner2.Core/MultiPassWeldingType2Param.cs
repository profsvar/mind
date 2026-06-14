using System;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType2Param : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int PositionKey = 2;

	private static readonly Action<MultiPassWeldingType2Param, double> SetPositionAction;

	private bool _isEnabled;

	private double _position;

	public override ParamType Type => ParamType.MultiPassWeldingType2;

	public bool IsInverted { get; }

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

	public double Position
	{
		get
		{
			lock (_locker)
			{
				return _position;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetPosition(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	static MultiPassWeldingType2Param()
	{
		SetPositionAction = delegate(MultiPassWeldingType2Param obj, double val)
		{
			obj.SetPosition(val);
		};
	}

	public MultiPassWeldingType2Param(bool isInverted, object locker, IMethodInvoker<int> notifyInvoker)
		: this(isInverted, isEnabled: false, 0.5, locker, notifyInvoker)
	{
	}

	public MultiPassWeldingType2Param(bool isInverted, bool isEnabled, double position, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidatePosition(position))
		{
			throw new ArgumentOutOfRangeException();
		}
		IsInverted = isInverted;
		_isEnabled = isEnabled;
		_position = position;
	}

	private MultiPassWeldingType2Param(bool isInverted, object locker)
		: base(locker, null, isReadOnly: true)
	{
		IsInverted = isInverted;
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

	private bool SetPosition(double val)
	{
		if (!ValidatePosition(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_position == val)
		{
			return false;
		}
		_position = val;
		return true;
	}

	public ITransactable TSetPosition(double val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			double position = _position;
			if (!SetPosition(val))
			{
				return EmptyTransaction.Instance;
			}
			return new Transaction<MultiPassWeldingType2Param, double>(BaseParam._notifyAction, 2, SetPositionAction, this, position);
		}
	}

	private static bool ValidatePosition(double val)
	{
		if (val >= 0.0)
		{
			return val <= 1.0;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new MultiPassWeldingType2Param(IsInverted, _locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is MultiPassWeldingType2Param multiPassWeldingType2Param))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = multiPassWeldingType2Param._isEnabled;
		_position = multiPassWeldingType2Param._position;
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
		recordWriter.EndianConverter.Convert(_position, array, 0);
		recordWriter.Write(2, array, 8);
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
			else if (record.Index == 2 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidatePosition(@double))
				{
					_position = @double;
					key |= 2;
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
		if (!(otherInstance is MultiPassWeldingType2Param multiPassWeldingType2Param))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(multiPassWeldingType2Param._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetPosition(multiPassWeldingType2Param._position))
		{
			num |= 2;
		}
		return num;
	}
}
