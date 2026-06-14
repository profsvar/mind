using System;

namespace SensorPositioner2.Core;

internal class RandomOutlierFilterParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int FilterSizeKey = 2;

	public const int RadiusKey = 4;

	private bool _isEnabled;

	private int _filterSize;

	private double _radius;

	public override ParamType Type => ParamType.RandomOutlierFilter;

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

	public int FilterSize
	{
		get
		{
			lock (_locker)
			{
				return _filterSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetFilterSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public double Radius
	{
		get
		{
			lock (_locker)
			{
				return _radius;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRadius(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public RandomOutlierFilterParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, 10, 1.0, locker, notifyInvoker)
	{
	}

	public RandomOutlierFilterParam(bool isEnabled, int filterSize, double radius, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateFilterSize(filterSize) || !ValidateRadius(radius))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_filterSize = filterSize;
		_radius = radius;
	}

	private RandomOutlierFilterParam(object locker)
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

	private bool SetFilterSize(int val)
	{
		if (!ValidateFilterSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_filterSize == val)
		{
			return false;
		}
		_filterSize = val;
		return true;
	}

	private bool SetRadius(double val)
	{
		if (!ValidateRadius(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_radius == val)
		{
			return false;
		}
		_radius = val;
		return true;
	}

	private static bool ValidateFilterSize(int val)
	{
		if (val >= 1)
		{
			return val <= 1024;
		}
		return false;
	}

	private static bool ValidateRadius(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new RandomOutlierFilterParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is RandomOutlierFilterParam randomOutlierFilterParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = randomOutlierFilterParam._isEnabled;
		_filterSize = randomOutlierFilterParam._filterSize;
		_radius = randomOutlierFilterParam._radius;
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
		recordWriter.EndianConverter.Convert(_filterSize, array, 0);
		recordWriter.Write(2, array, 4);
		recordWriter.EndianConverter.Convert(_radius, array, 0);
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
			else if (record.Index == 2 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int @int = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateFilterSize(@int))
				{
					_filterSize = @int;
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
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateRadius(@double))
				{
					_radius = @double;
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
		if (!(otherInstance is RandomOutlierFilterParam randomOutlierFilterParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(randomOutlierFilterParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetFilterSize(randomOutlierFilterParam._filterSize))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetRadius(randomOutlierFilterParam._radius))
		{
			num |= 4;
		}
		return num;
	}
}
