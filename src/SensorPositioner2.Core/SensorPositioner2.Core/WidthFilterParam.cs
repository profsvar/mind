using System;

namespace SensorPositioner2.Core;

internal class WidthFilterParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int MinYKey = 2;

	public const int MaxYKey = 4;

	private bool _isEnabled;

	private double _minY;

	private double _maxY;

	public override ParamType Type => ParamType.WidthFilter;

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

	public double MinY
	{
		get
		{
			lock (_locker)
			{
				return _minY;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinY(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public double MaxY
	{
		get
		{
			lock (_locker)
			{
				return _maxY;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMaxY(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public WidthFilterParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, -100.0, 100.0, locker, notifyInvoker)
	{
	}

	public WidthFilterParam(bool isEnabled, double minY, double maxY, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateCoord(minY) || !ValidateCoord(maxY))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_minY = minY;
		_maxY = maxY;
	}

	private WidthFilterParam(object locker)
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

	private bool SetMinY(double val)
	{
		if (!ValidateCoord(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_minY == val)
		{
			return false;
		}
		_minY = val;
		return true;
	}

	private bool SetMaxY(double val)
	{
		if (!ValidateCoord(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_maxY == val)
		{
			return false;
		}
		_maxY = val;
		return true;
	}

	private static bool ValidateCoord(double val)
	{
		if (val >= -10000.0)
		{
			return val <= 10000.0;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new WidthFilterParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is WidthFilterParam widthFilterParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = widthFilterParam._isEnabled;
		_minY = widthFilterParam._minY;
		_maxY = widthFilterParam._maxY;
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
		recordWriter.EndianConverter.Convert(_minY, array, 0);
		recordWriter.Write(2, array, 8);
		recordWriter.EndianConverter.Convert(_maxY, array, 0);
		recordWriter.Write(3, array, 8);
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
				if (ValidateCoord(@double))
				{
					_minY = @double;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double2 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateCoord(double2))
				{
					_maxY = double2;
					key |= 4;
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
		if (!(otherInstance is WidthFilterParam widthFilterParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(widthFilterParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetMinY(widthFilterParam._minY))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetMaxY(widthFilterParam._maxY))
		{
			num |= 4;
		}
		return num;
	}
}
