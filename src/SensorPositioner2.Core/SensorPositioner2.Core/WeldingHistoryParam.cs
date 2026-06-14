using System;

namespace SensorPositioner2.Core;

internal class WeldingHistoryParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int HeightAreaKey = 2;

	public const int DepthAreaKey = 4;

	private bool _isEnabled;

	private double _heightArea;

	private double _depthArea;

	public override ParamType Type => ParamType.WeldingHistory;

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

	public double HeightArea
	{
		get
		{
			lock (_locker)
			{
				return _heightArea;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetHeightArea(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public double DepthArea
	{
		get
		{
			lock (_locker)
			{
				return _depthArea;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetDepthArea(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public WeldingHistoryParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, 10.0, 10.0, locker, notifyInvoker)
	{
	}

	public WeldingHistoryParam(bool isEnabled, double heightArea, double depthArea, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateHeightArea(heightArea) || !ValidateDepthArea(depthArea))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_heightArea = heightArea;
		_depthArea = depthArea;
	}

	private WeldingHistoryParam(object locker)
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

	private bool SetHeightArea(double val)
	{
		if (!ValidateHeightArea(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_heightArea == val)
		{
			return false;
		}
		_heightArea = val;
		return true;
	}

	private bool SetDepthArea(double val)
	{
		if (!ValidateDepthArea(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_depthArea == val)
		{
			return false;
		}
		_depthArea = val;
		return true;
	}

	private static bool ValidateHeightArea(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	private static bool ValidateDepthArea(double val)
	{
		if (val >= 0.01)
		{
			return val <= 10000.0;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new WeldingHistoryParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is WeldingHistoryParam weldingHistoryParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = weldingHistoryParam._isEnabled;
		_heightArea = weldingHistoryParam._heightArea;
		_depthArea = weldingHistoryParam._depthArea;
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
		recordWriter.EndianConverter.Convert(_heightArea, array, 0);
		recordWriter.Write(2, array, 8);
		recordWriter.EndianConverter.Convert(_depthArea, array, 0);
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
				if (ValidateHeightArea(@double))
				{
					_heightArea = @double;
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
				if (ValidateDepthArea(double2))
				{
					_depthArea = double2;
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
		if (!(otherInstance is WeldingHistoryParam weldingHistoryParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(weldingHistoryParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetHeightArea(weldingHistoryParam._heightArea))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetDepthArea(weldingHistoryParam._depthArea))
		{
			num |= 4;
		}
		return num;
	}
}
