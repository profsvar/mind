using System;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType1Param : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int RowCountKey = 2;

	public const int RowPositionKey = 4;

	public const int StepKey = 8;

	public const int RootPassagesKey = 16;

	private static readonly Action<MultiPassWeldingType1Param, int> SetRowCountAction;

	private static readonly Action<MultiPassWeldingType1Param, int> SetRowPositionAction;

	private bool _isEnabled;

	private int _rowCount;

	private int _rowPosition;

	private double _step;

	private int _rootPassages;

	public override ParamType Type => ParamType.MultiPassWeldingType1;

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

	public int RowCount
	{
		get
		{
			lock (_locker)
			{
				return _rowCount;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRowCount(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public int RowPosition
	{
		get
		{
			lock (_locker)
			{
				return _rowPosition;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRowPosition(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public double Step
	{
		get
		{
			lock (_locker)
			{
				return _step;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetStep(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public int RootPassages
	{
		get
		{
			lock (_locker)
			{
				return _rootPassages;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRootPassages(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double Position
	{
		get
		{
			lock (_locker)
			{
				if (_rowPosition > _rowCount || _rowPosition == 0)
				{
					return double.NaN;
				}
				if (_rowCount == 1)
				{
					return 0.5;
				}
				return ((double)_rowPosition - 1.0) / (double)checked(_rowCount - 1);
			}
		}
	}

	static MultiPassWeldingType1Param()
	{
		SetRowCountAction = delegate(MultiPassWeldingType1Param obj, int val)
		{
			obj.SetRowCount(val);
		};
		SetRowPositionAction = delegate(MultiPassWeldingType1Param obj, int val)
		{
			obj.SetRowPosition(val);
		};
	}

	public MultiPassWeldingType1Param(bool isInverted, object locker, IMethodInvoker<int> notifyInvoker)
		: this(isInverted, isEnabled: false, 1, 0, 5.0, 1, locker, notifyInvoker)
	{
	}

	public MultiPassWeldingType1Param(bool isInverted, bool isEnabled, int rowCount, int rowPosition, double step, int rootPassages, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateRowCount(rowCount) || !ValidateRowPosition(rowPosition) || !ValidateStep(step) || !ValidateRootPassages(rootPassages))
		{
			throw new ArgumentOutOfRangeException();
		}
		IsInverted = isInverted;
		_isEnabled = isEnabled;
		_rowCount = rowCount;
		_rowPosition = rowPosition;
		_step = step;
		_rootPassages = rootPassages;
	}

	private MultiPassWeldingType1Param(bool isInverted, object locker)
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

	private bool SetRowCount(int val)
	{
		if (!ValidateRowCount(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_rowCount == val)
		{
			return false;
		}
		_rowCount = val;
		return true;
	}

	private bool SetRowPosition(int val)
	{
		if (!ValidateRowPosition(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_rowPosition == val)
		{
			return false;
		}
		_rowPosition = val;
		return true;
	}

	private bool SetStep(double val)
	{
		if (!ValidateStep(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_step == val)
		{
			return false;
		}
		_step = val;
		return true;
	}

	private bool SetRootPassages(int val)
	{
		if (!ValidateRootPassages(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_rootPassages == val)
		{
			return false;
		}
		_rootPassages = val;
		return true;
	}

	public ITransactable TSetRowCount(int val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			int rowCount = _rowCount;
			if (!SetRowCount(val))
			{
				return EmptyTransaction.Instance;
			}
			return new Transaction<MultiPassWeldingType1Param, int>(BaseParam._notifyAction, 2, SetRowCountAction, this, rowCount);
		}
	}

	public ITransactable TSetRowPosition(int val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			int rowPosition = _rowPosition;
			if (!SetRowPosition(val))
			{
				return EmptyTransaction.Instance;
			}
			return new Transaction<MultiPassWeldingType1Param, int>(BaseParam._notifyAction, 4, SetRowPositionAction, this, rowPosition);
		}
	}

	private static bool ValidateRowCount(int val)
	{
		if (val >= 1)
		{
			return val <= 12;
		}
		return false;
	}

	private static bool ValidateRowPosition(int val)
	{
		if (val >= 0)
		{
			return val <= 12;
		}
		return false;
	}

	private static bool ValidateStep(double val)
	{
		if (val >= 0.1)
		{
			return val <= 1000.0;
		}
		return false;
	}

	private static bool ValidateRootPassages(int val)
	{
		if (val >= 0)
		{
			return val <= 1000;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new MultiPassWeldingType1Param(IsInverted, _locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is MultiPassWeldingType1Param multiPassWeldingType1Param))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = multiPassWeldingType1Param._isEnabled;
		_rowCount = multiPassWeldingType1Param._rowCount;
		_rowPosition = multiPassWeldingType1Param._rowPosition;
		_step = multiPassWeldingType1Param._step;
		_rootPassages = multiPassWeldingType1Param._rootPassages;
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
		recordWriter.EndianConverter.Convert(_rowCount, array, 0);
		recordWriter.Write(2, array, 4);
		recordWriter.EndianConverter.Convert(_rowPosition, array, 0);
		recordWriter.Write(3, array, 4);
		recordWriter.EndianConverter.Convert(_step, array, 0);
		recordWriter.Write(4, array, 8);
		recordWriter.EndianConverter.Convert(_rootPassages, array, 0);
		recordWriter.Write(5, array, 4);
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
			else if (record.Index == 2 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int @int = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateRowCount(@int))
				{
					_rowCount = @int;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int2 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateRowPosition(int2))
				{
					_rowPosition = int2;
					key |= 4;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 4 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateStep(@double))
				{
					_step = @double;
					key |= 8;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 5 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int3 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateRootPassages(int3))
				{
					_rootPassages = int3;
					key |= 16;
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
		if (!(otherInstance is MultiPassWeldingType1Param multiPassWeldingType1Param))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(multiPassWeldingType1Param._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetRowCount(multiPassWeldingType1Param._rowCount))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetRowPosition(multiPassWeldingType1Param._rowPosition))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetStep(multiPassWeldingType1Param._step))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetRootPassages(multiPassWeldingType1Param._rootPassages))
		{
			num |= 0x10;
		}
		return num;
	}
}
