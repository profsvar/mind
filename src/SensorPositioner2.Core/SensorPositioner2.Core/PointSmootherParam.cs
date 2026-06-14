using System;

namespace SensorPositioner2.Core;

internal class PointSmootherParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int SmoothFilterSizeKey = 2;

	public const int MedianFilterHalfSizeKey = 4;

	private bool _isEnabled;

	private int _smoothFilterSize;

	private int _medianFilterHalfSize;

	public override ParamType Type { get; }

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

	public int SmoothFilterSize
	{
		get
		{
			lock (_locker)
			{
				return _smoothFilterSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSmoothFilterSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public int MedianFilterHalfSize
	{
		get
		{
			lock (_locker)
			{
				return _medianFilterHalfSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMedianFilterHalfSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public PointSmootherParam(ParamType type, object locker, IMethodInvoker<int> notifyInvoker)
		: this(type, isEnabled: false, 5, 1, locker, notifyInvoker)
	{
	}

	public PointSmootherParam(ParamType type, bool isEnabled, int smoothFilterSize, int medianFilterHalfSize, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateType(type) || !ValidateSmoothFilterSize(smoothFilterSize) || !ValidateMedianFilterHalfSize(medianFilterHalfSize))
		{
			throw new ArgumentOutOfRangeException();
		}
		Type = type;
		_isEnabled = isEnabled;
		_smoothFilterSize = smoothFilterSize;
		_medianFilterHalfSize = medianFilterHalfSize;
	}

	private PointSmootherParam(ParamType type, object locker)
		: base(locker, null, isReadOnly: true)
	{
		Type = type;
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

	private bool SetSmoothFilterSize(int val)
	{
		if (!ValidateSmoothFilterSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_smoothFilterSize == val)
		{
			return false;
		}
		_smoothFilterSize = val;
		return true;
	}

	private bool SetMedianFilterHalfSize(int val)
	{
		if (!ValidateMedianFilterHalfSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_medianFilterHalfSize == val)
		{
			return false;
		}
		_medianFilterHalfSize = val;
		return true;
	}

	private static bool ValidateType(ParamType val)
	{
		if (val != ParamType.PointSmootherBeginning)
		{
			return val == ParamType.PointSmootherEnding;
		}
		return true;
	}

	private static bool ValidateSmoothFilterSize(int val)
	{
		if (val >= 1)
		{
			return val <= 1024;
		}
		return false;
	}

	private static bool ValidateMedianFilterHalfSize(int val)
	{
		if (val >= 0)
		{
			return val <= 511;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new PointSmootherParam(Type, _locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is PointSmootherParam pointSmootherParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = pointSmootherParam._isEnabled;
		_smoothFilterSize = pointSmootherParam._smoothFilterSize;
		_medianFilterHalfSize = pointSmootherParam._medianFilterHalfSize;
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
		recordWriter.EndianConverter.Convert(_smoothFilterSize, array, 0);
		recordWriter.Write(2, array, 4);
		recordWriter.EndianConverter.Convert(_medianFilterHalfSize, array, 0);
		recordWriter.Write(3, array, 4);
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
				if (ValidateSmoothFilterSize(@int))
				{
					_smoothFilterSize = @int;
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
				if (ValidateMedianFilterHalfSize(int2))
				{
					_medianFilterHalfSize = int2;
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
		if (!(otherInstance is PointSmootherParam pointSmootherParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(pointSmootherParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSmoothFilterSize(pointSmootherParam._smoothFilterSize))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetMedianFilterHalfSize(pointSmootherParam._medianFilterHalfSize))
		{
			num |= 4;
		}
		return num;
	}
}
